import { Link } from 'react-router-dom'
import { ordersApi } from '../api/client'
import useFetch from '../hooks/useFetch'
import StatusPill from '../components/StatusPill'
import { EmptyState, ErrorBox, Spinner } from '../components/Status'
import { formatDateTime, formatPrice, isFinalStatus } from '../utils'

export default function MyOrdersPage() {
  const { data: orders, loading, error, reload } = useFetch(ordersApi.getMine)

  if (loading && !orders) return <Spinner text="Loading your orders..." />
  if (error) return <ErrorBox message={error} onRetry={reload} />

  if (orders.length === 0) {
    return (
      <EmptyState icon="🧾" title="No orders yet">
        <p>Your orders will show up here.</p>
        <Link to="/" className="btn">
          Order something
        </Link>
      </EmptyState>
    )
  }

  const active = orders.filter((o) => !isFinalStatus(o.status))
  const past = orders.filter((o) => isFinalStatus(o.status))

  const renderOrder = (o) => (
    <Link key={o.id} to={`/orders/${o.orderNumber}`} className="order-row">
      <div className="order-row-main">
        <strong>{o.restaurantName}</strong>
        <span className="muted small">
          {o.orderNumber} · {formatDateTime(o.createdAt)}
        </span>
        <span className="small order-items-line">
          {o.items.map((i) => `${i.name} × ${i.quantity}`).join(', ')}
        </span>
      </div>
      <div className="order-row-side">
        <StatusPill status={o.status} />
        <strong>{formatPrice(o.totalAmount)}</strong>
      </div>
    </Link>
  )

  return (
    <div className="orders-page">
      <h1>My orders</h1>

      {active.length > 0 && (
        <>
          <h2 className="section-title">In progress</h2>
          <div className="order-list">{active.map(renderOrder)}</div>
        </>
      )}

      {past.length > 0 && (
        <>
          <h2 className="section-title">Past orders</h2>
          <div className="order-list">{past.map(renderOrder)}</div>
        </>
      )}
    </div>
  )
}
