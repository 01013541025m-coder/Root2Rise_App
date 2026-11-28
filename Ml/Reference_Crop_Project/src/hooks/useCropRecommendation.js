import { useEffect, useMemo, useState } from 'react'
import { findCropProfile } from '../data/crops'
import { SAMPLE_READINGS } from '../data/sampleReadings'
import {
  FEATURES,
  emptyValues,
  getFeature,
  toPredictionPayload,
  validateAll,
  validateFeature,
} from '../data/features'
import { requestCropRecommendation } from '../services/predict'

export function useCropRecommendation() {
  const [values, setValues] = useState(emptyValues)
  const [errors, setErrors] = useState({})
  const [attempted, setAttempted] = useState(false)
  const [status, setStatus] = useState('idle')
  const [result, setResult] = useState(null)
  const [errorMessage, setErrorMessage] = useState('')
  const [errorCode, setErrorCode] = useState('')
  const [requestId, setRequestId] = useState(0)

  const completedCount = useMemo(
    () => FEATURES.filter((feature) => String(values[feature.key]).trim() !== '').length,
    [values],
  )

  useEffect(() => {
    if (!requestId || window.matchMedia('(min-width: 1280px)').matches) return
    document.getElementById('recommendation-result')?.scrollIntoView({
      behavior: 'smooth',
      block: 'start',
    })
  }, [requestId, status])

  function handleChange(key, raw) {
    setValues((current) => ({ ...current, [key]: raw }))
    setErrors((current) => {
      if (!current[key] && !attempted) return current
      const message = validateFeature(getFeature(key), raw)
      const next = { ...current }
      if (message) next[key] = message
      else delete next[key]
      return next
    })
  }

  function handleBlur(key, raw) {
    const message = validateFeature(getFeature(key), raw)
    const isEmpty = String(raw ?? '').trim() === ''
    setErrors((current) => {
      const next = { ...current }
      if (message && !(isEmpty && !attempted)) next[key] = message
      else delete next[key]
      return next
    })
  }

  async function handleSubmit(event) {
    event.preventDefault()
    setAttempted(true)
    const nextErrors = validateAll(values)
    setErrors(nextErrors)

    if (Object.keys(nextErrors).length > 0) {
      const firstInvalid = FEATURES.find((feature) => nextErrors[feature.key])
      document.getElementById(`feature-${firstInvalid?.key}`)?.focus()
      return
    }

    const payload = toPredictionPayload(values)
    setStatus('loading')
    setErrorMessage('')
    setErrorCode('')
    setRequestId((current) => current + 1)

    try {
      const prediction = await requestCropRecommendation(payload)
      const profile = findCropProfile(prediction.crop)
      setResult({
        cropName: profile?.name || prediction.crop,
        rawName: prediction.crop,
        confidence: prediction.confidence,
        description: prediction.description,
        profile,
        payload,
        submittedAt: new Date().toISOString(),
      })
      setStatus('success')
    } catch (error) {
      setResult(null)
      setErrorMessage(error.message || 'The prediction service could not be reached.')
      setErrorCode(error.code || 'API_ERROR')
      setStatus('error')
    }
  }

  function clearAll() {
    setValues(emptyValues())
    setErrors({})
    setAttempted(false)
    setStatus('idle')
    setResult(null)
    setErrorMessage('')
    setErrorCode('')
  }

  function generateValues() {
    const current = JSON.stringify(values)
    const choices = SAMPLE_READINGS.filter((sample) => JSON.stringify(sample) !== current)
    const pool = choices.length > 0 ? choices : SAMPLE_READINGS
    const sample = pool[Math.floor(Math.random() * pool.length)]
    setValues({ ...sample })
    setErrors({})
    setAttempted(false)
    setErrorMessage('')
    setErrorCode('')
    if (status === 'error') {
      setStatus('idle')
      setResult(null)
    }
  }

  function prepareAnother() {
    setStatus('idle')
    setResult(null)
    setErrorMessage('')
    setErrorCode('')
    document.getElementById('feature-N')?.focus()
  }

  return {
    values,
    errors,
    attempted,
    status,
    result,
    errorMessage,
    errorCode,
    completedCount,
    handleChange,
    handleBlur,
    handleSubmit,
    clearAll,
    generateValues,
    prepareAnother,
  }
}
