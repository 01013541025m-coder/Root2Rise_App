import { useEffect, useState } from 'react'

const fields = [
  { key: 'N', label: 'Nitrogen (N)', unit: 'kg/ha', min: 0, max: 200 },
  { key: 'P', label: 'Phosphorus (P)', unit: 'kg/ha', min: 0, max: 200 },
  { key: 'K', label: 'Potassium (K)', unit: 'kg/ha', min: 0, max: 250 },
  { key: 'temperature', label: 'Temperature', unit: '°C', min: 0, max: 55 },
  { key: 'humidity', label: 'Humidity', unit: '%', min: 0, max: 100 },
  { key: 'ph', label: 'Soil pH', unit: 'pH', min: 0, max: 14 },
  { key: 'rainfall', label: 'Rainfall', unit: 'mm', min: 0, max: 400 },
]

const emptyValues = () => Object.fromEntries(fields.map(({ key }) => [key, '']))

export default function SoilRecommendationPage() {
  const [values, setValues] = useState(emptyValues)
  const [serviceStatus, setServiceStatus] = useState('checking')
  const [statusMessage, setStatusMessage] = useState('Checking the local Soil model service…')
  const [crop, setCrop] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  async function checkService() {
    try {
      const response = await fetch('/api/soil-recommendations/status', { credentials: 'include' })
      const status = await response.json()
      setServiceStatus(status.status === 'connected' ? 'connected' : 'not_connected')
      setStatusMessage(status.message || 'Soil model service is not connected.')
    } catch {
      setServiceStatus('not_connected')
      setStatusMessage('Soil model service is not connected. No recommendations are generated.')
    }
  }

  useEffect(() => { checkService() }, [])

  async function submit(event) {
    event.preventDefault()
    setError('')
    setCrop('')
    setBusy(true)
    try {
      const payload = Object.fromEntries(fields.map(({ key }) => [key, Number(values[key])]))
      const response = await fetch('/api/soil-recommendations', {
        method: 'POST',
        credentials: 'include',
        headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
        body: JSON.stringify(payload),
      })
      const body = await response.json().catch(() => ({}))
      if (!response.ok) throw new Error(body.detail || body.title || body.message || 'The Soil model could not return a recommendation.')
      if (typeof body.predicted_crop !== 'string' || !body.predicted_crop.trim()) {
        throw new Error('The Soil service response did not contain one crop name.')
      }
      setCrop(body.predicted_crop.trim())
    } catch (requestError) {
      setError(requestError.message || 'No crop was recommended.')
      await checkService()
    } finally {
      setBusy(false)
    }
  }

  return <>
    <header className="page-heading"><div><span className="eyebrow">SOIL-BASED CROP RECOMMENDATION</span><h1>Find crops for your soil</h1><p>Enter soil test and environmental measurements to request one crop recommendation.</p></div></header>
    <section className="panel" aria-labelledby="soil-service-heading">
      <div className="section-head">
        <div><span className="eyebrow">MODEL CONNECTION</span><h2 id="soil-service-heading">Soil recommendation service</h2></div>
        <span className={`model-badge ${serviceStatus === 'connected' ? 'model-connected' : ''}`} role="status">
          {serviceStatus === 'checking' ? 'Checking…' : serviceStatus === 'connected' ? 'Model connected' : 'Model not connected yet'}
        </span>
      </div>
      <p>{statusMessage}</p>
      <p className="fine-print">Inputs use the dataset contract: N, P and K in kg/ha, temperature in °C, humidity in %, soil pH, and rainfall in mm. Rainfall period follows the source dataset and is not specified there.</p>
      <form onSubmit={submit}>
        <div className="soil-live-fields">
          {fields.map((field) => <label className="field-label" key={field.key} htmlFor={`soil-${field.key}`}>
            {field.label} <small>({field.unit})</small>
            <input className="form-control" id={`soil-${field.key}`} name={field.key} type="number" inputMode="decimal" step="any" min={field.min} max={field.max} required value={values[field.key]} onChange={(event) => setValues((current) => ({ ...current, [field.key]: event.target.value }))} />
          </label>)}
        </div>
        {error && <p className="soil-error" role="alert">{error}</p>}
        {crop && <div className="soil-result" role="status" aria-live="polite"><span className="eyebrow">MODEL OUTPUT · ONE SUITABLE CROP</span><h3>{crop}</h3><p>This is the crop returned by the trained Soil recommendation model.</p></div>}
        <div className="soil-actions">
          <button className="btn-primary-green" type="submit" disabled={busy || serviceStatus !== 'connected'}>{busy ? 'Requesting recommendation…' : 'Get crop recommendation'}</button>
          <button className="btn-outline-green" type="button" onClick={checkService} disabled={busy}>Check model connection</button>
        </div>
      </form>
    </section>
  </>
}
