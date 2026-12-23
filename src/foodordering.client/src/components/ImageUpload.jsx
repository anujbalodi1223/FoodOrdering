import { useId, useState } from 'react'
import { getErrorMessage, restaurantsApi } from '../api/client'

const MAX_MB = 2

export default function ImageUpload({ label = 'Photo', value, onChange, small = false }) {
  const inputId = useId()
  const [uploading, setUploading] = useState(false)
  const [error, setError] = useState('')

  const handleFile = async (e) => {
    const file = e.target.files?.[0]
    e.target.value = ''
    if (!file) return

    if (file.size > MAX_MB * 1024 * 1024) {
      setError(`Image must be ${MAX_MB} MB or smaller.`)
      return
    }

    setUploading(true)
    setError('')
    try {
      onChange(await restaurantsApi.uploadImage(file))
    } catch (err) {
      setError(getErrorMessage(err))
    } finally {
      setUploading(false)
    }
  }

  return (
    <div className="image-field">
      <span className="field-label">{label}</span>

      {value ? (
        <div className={`image-preview ${small ? 'small' : ''}`}>
          <img src={value} alt="" />
          <button type="button" className="image-remove" onClick={() => onChange('')}>
            Remove
          </button>
        </div>
      ) : (
        <label htmlFor={inputId} className={`image-drop ${small ? 'small' : ''}`}>
          <input id={inputId} type="file" accept="image/png,image/jpeg,image/webp" onChange={handleFile} />
          <span className="image-drop-icon">📷</span>
          <strong>{uploading ? 'Uploading...' : 'Click to upload a photo'}</strong>
          <span className="muted small">JPG, PNG or WEBP, up to {MAX_MB} MB</span>
        </label>
      )}

      {error && <p className="field-error">{error}</p>}
    </div>
  )
}
