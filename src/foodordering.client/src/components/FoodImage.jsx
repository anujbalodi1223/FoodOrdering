import { useState } from 'react'
import { foodEmoji } from '../utils'

// photo if there is one, otherwise a gradient with a food emoji
export default function FoodImage({ src, alt = '', hint = '', className = '' }) {
  const [failedSrc, setFailedSrc] = useState(null)

  if (!src || failedSrc === src) {
    return (
      <div className={`food-fallback ${className}`} aria-hidden="true">
        <span>{foodEmoji(hint || alt)}</span>
      </div>
    )
  }

  return <img src={src} alt={alt} className={className} loading="lazy" onError={() => setFailedSrc(src)} />
}
