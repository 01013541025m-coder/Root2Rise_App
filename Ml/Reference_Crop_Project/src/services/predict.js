const DEFAULT_API_BASE = 'http://localhost:5050'

export const API_BASE_URL = String(import.meta.env.VITE_API_BASE_URL || DEFAULT_API_BASE).replace(/\/$/, '')
export const PREDICT_PATH = '/predict'

export class PredictionError extends Error {
  constructor(message, code) {
    super(message)
    this.name = 'PredictionError'
    this.code = code
  }
}

function apiUrl(path) {
  return `${API_BASE_URL}${path}`
}

function unreachable(message) {
  return new PredictionError(message, 'UNREACHABLE')
}

function readCropName(data) {
  if (typeof data === 'string') return data.trim()
  if (!data || typeof data !== 'object') return ''
  const raw =
    data.predicted_crop ?? data.crop ?? data.recommended_crop ?? data.prediction ?? data.label ?? data.result
  if (typeof raw === 'string') return raw.trim()
  if (raw && typeof raw === 'object') {
    const nested = raw.name || raw.label || raw.crop
    return typeof nested === 'string' ? nested.trim() : ''
  }
  return ''
}

function readConfidence(value) {
  if (typeof value !== 'number' || !Number.isFinite(value) || value < 0) return null
  const percent = value <= 1 ? value * 100 : value
  if (percent > 100) return null
  return Math.round(percent * 10) / 10
}

function readDescription(data) {
  if (!data || typeof data !== 'object') return ''
  const text = data.description || data.summary || data.details
  return typeof text === 'string' ? text.trim() : ''
}

async function readBody(response) {
  const text = await response.text()
  if (!text) return { data: null, text: '' }
  try {
    return { data: JSON.parse(text), text }
  } catch {
    return { data: null, text }
  }
}

function errorFromStatus(response, data, text) {
  const serverMessage =
    (data && (data.message || data.error || data.detail)) ||
    (text && !text.trim().startsWith('<') ? text.trim() : '')

  if (
    response.status >= 500 &&
    (!serverMessage || /ECONNREFUSED|ECONNRESET|proxy|socket|connect/i.test(serverMessage))
  ) {
    return unreachable(
      'The Flask prediction service is not running, so no crop was recommended. Start the API, then submit these measurements again.',
    )
  }

  if (response.status === 404) {
    return new PredictionError(
      `POST ${API_BASE_URL}${PREDICT_PATH} was not found. No crop was recommended.`,
      'NOT_FOUND',
    )
  }

  if (response.status === 400 || response.status === 422) {
    return new PredictionError(
      serverMessage || 'The prediction service rejected these measurements.',
      'REJECTED',
    )
  }

  return new PredictionError(
    serverMessage || `The prediction service responded with status ${response.status}. No crop was recommended.`,
    'API_ERROR',
  )
}

export async function requestCropRecommendation(payload) {
  const controller = new AbortController()
  const timeout = setTimeout(() => controller.abort(), 20000)

  try {
    const response = await fetch(apiUrl(PREDICT_PATH), {
      method: 'POST',
      headers: {
        Accept: 'application/json',
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(payload),
      signal: controller.signal,
    })

    const { data, text } = await readBody(response)
    if (!response.ok) throw errorFromStatus(response, data, text)

    const crop = readCropName(data)
    if (!crop) {
      throw new PredictionError(
        'The service responded, but it did not include a crop name. Nothing was recommended on this page.',
        'INVALID_RESPONSE',
      )
    }

    return {
      crop,
      confidence: readConfidence(data && typeof data === 'object' ? data.confidence ?? data.score : null),
      description: readDescription(data),
    }
  } catch (error) {
    if (error instanceof PredictionError) throw error
    if (error.name === 'AbortError') {
      throw new PredictionError(
        'The prediction service did not respond in time. No crop was recommended.',
        'TIMEOUT',
      )
    }
    throw unreachable(
      'The Flask prediction service is not reachable, so no crop was recommended. Start the API, then submit these measurements again.',
    )
  } finally {
    clearTimeout(timeout)
  }
}

export function predictionErrorTitle(code) {
  switch (code) {
    case 'UNREACHABLE':
    case 'TIMEOUT':
      return 'Prediction service unavailable'
    case 'NOT_FOUND':
      return 'Prediction route not found'
    case 'REJECTED':
      return 'Measurements were rejected'
    case 'INVALID_RESPONSE':
      return 'Unexpected service response'
    default:
      return 'Could not complete the prediction'
  }
}
