import { formatTime } from '../utils'

const STEPS = [
  { status: 'Pending', label: 'Order placed', icon: '🧾' },
  { status: 'Paid', label: 'Payment done', icon: '💳' },
  { status: 'Preparing', label: 'Preparing', icon: '👨‍🍳' },
  { status: 'OutForDelivery', label: 'On the way', icon: '🛵' },
  { status: 'Delivered', label: 'Delivered', icon: '😋' },
]

export default function OrderTimeline({ order }) {
  const current = STEPS.findIndex((s) => s.status === order.status)

  const timeFor = (status) => {
    if (status === 'Pending') return order.createdAt
    if (status === 'Paid') return order.paidAt
    if (status === 'Delivered') return order.deliveredAt
    return null
  }

  return (
    <ol className="timeline">
      {STEPS.map((step, i) => {
        const state = i < current ? 'done' : i === current ? 'current' : 'todo'
        const time = state !== 'todo' ? timeFor(step.status) : null
        return (
          <li key={step.status} className={`timeline-step ${state}`}>
            <span className="timeline-icon">{step.icon}</span>
            <span className="timeline-label">{step.label}</span>
            {time && <span className="timeline-time">{formatTime(time)}</span>}
          </li>
        )
      })}
    </ol>
  )
}
