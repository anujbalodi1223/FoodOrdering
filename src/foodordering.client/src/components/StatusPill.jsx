import { statusInfo } from '../utils'

export default function StatusPill({ status }) {
  const info = statusInfo(status)
  return <span className={`status-pill tone-${info.tone}`}>{info.short}</span>
}
