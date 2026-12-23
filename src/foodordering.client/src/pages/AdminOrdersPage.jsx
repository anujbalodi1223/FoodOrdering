import { useCallback, useEffect, useState } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import { adminApi, getErrorMessage, ordersApi } from '../api/client'
import { useToast } from '../context/ToastContext'
import useFetch from '../hooks/useFetch'
import StatusPill from '../components/StatusPill'
import ConfirmDialog from '../components/ConfirmDialog'
import { EmptyState, ErrorBox, Spinner } from '../components/Status'
import { formatPrice, timeAgo } from '../utils'

const FILTERS = [
  ['', 'All'],
  ['Active', 'Active'],
  ['Paid', 'New'],
  ['Preparing', 'Preparing'],
  ['OutForDelivery', 'On the way'],
  ['Delivered', 'Delivered'],
  ['Cancelled', 'Cancelled'],
]

const NEXT_ACTION = {
  Paid: 'Start preparing',
  Preparing: 'Send for delivery',
  OutForDelivery: 'Mark delivered',
}

const REFRESH_MS = 10000

export default function AdminOrdersPage() {
  const [params, setParams] = useSearchParams()
  const status = params.get('status') ?? ''
  const { showToast } = useToast()

  const fetcher = useCallback(() => adminApi.orders(status), [status])
  const { data: orders, loading, error, reload } = useFetch(fetcher)

  const [busy, setBusy] = useState(null)
  const [toCancel, setToCancel] = useState(null)

  // new orders keep coming in, refresh the list every few seconds
  useEffect(() => {
    const timer = setInterval(reload, REFRESH_MS)
    return () => clearInterval(timer)
  }, [reload])

  const advance = async (order) => {
    setBusy(order.orderNumber)
    try {
      const updated = await adminApi.advance(order.orderNumber)
      showToast(`${updated.orderNumber}: ${NEXT_ACTION[order.status] ? 'updated' : 'done'}`)
      reload()
    } catch (err) {
      showToast(getErrorMessage(err), 'error')
    } finally {
      setBusy(null)
    }
  }

  const cancel = async () => {
    setBusy(toCancel.orderNumber)
    try {
      await ordersApi.cancel(toCancel.orderNumber)
      showToast(`${toCancel.orderNumber} cancelled`)
      setToCancel(null)
      reload()
    } catch (err) {
      showToast(getErrorMessage(err), 'error')
    } finally {
      setBusy(null)
    }
  }

  return (
    <div className="admin-page">
      <div className="dashboard-head">
        <div>
          <h1>Orders</h1>
          <p className="muted">Move orders forward as the kitchen works on them. The list refreshes by itself.</p>
        </div>
      </div>

      <div className="filter-bar">
        {FILTERS.map(([value, label]) => (
          <button
            key={label}
            type="button"
            className={`chip ${status === value ? 'active' : ''}`}
            onClick={() => setParams(value ? { status: value } : {}, { replace: true })}
          >
            {label}
          </button>
        ))}
      </div>

      {loading && !orders && <Spinner text="Loading orders..." />}
      <ErrorBox message={error} onRetry={reload} />

      {orders?.length === 0 && <EmptyState icon="🧾" title="No orders here" />}

      <div className="admin-order-list">
        {orders?.map((o) => (
          <article key={o.id} className="admin-order">
            <div className="admin-order-head">
              <div>
                <Link to={`/orders/${o.orderNumber}`} className="table-title">
                  {o.orderNumber}
                </Link>
                <span className="muted small">
                  {o.restaurantName} · {timeAgo(o.createdAt)}
                </span>
              </div>
              <StatusPill status={o.status} />
            </div>

            <p className="admin-order-items">{o.items.map((i) => `${i.quantity}× ${i.name}`).join(', ')}</p>

            <div className="admin-order-meta">
              <span>
                👤 {o.customerName} · {o.phone}
              </span>
              <span className="muted small">📍 {o.deliveryAddress}</span>
              {o.note && <span className="note-box small">📝 {o.note}</span>}
            </div>

            <div className="admin-order-foot">
              <strong>{formatPrice(o.totalAmount)}</strong>
              <div className="button-row">
                {['Pending', 'Paid', 'Preparing', 'OutForDelivery'].includes(o.status) && (
                  <button
                    type="button"
                    className="btn btn-danger-outline btn-small"
                    onClick={() => setToCancel(o)}
                    disabled={busy === o.orderNumber}
                  >
                    Cancel
                  </button>
                )}
                {NEXT_ACTION[o.status] && (
                  <button
                    type="button"
                    className="btn btn-small"
                    onClick={() => advance(o)}
                    disabled={busy === o.orderNumber}
                  >
                    {busy === o.orderNumber ? 'Saving...' : NEXT_ACTION[o.status]}
                  </button>
                )}
              </div>
            </div>
          </article>
        ))}
      </div>

      <ConfirmDialog
        open={!!toCancel}
        title={`Cancel ${toCancel?.orderNumber}?`}
        confirmLabel="Cancel order"
        busy={busy === toCancel?.orderNumber}
        busyLabel="Cancelling..."
        onConfirm={cancel}
        onClose={() => setToCancel(null)}
      >
        {toCancel?.paidAt
          ? `The customer will be refunded ${formatPrice(toCancel.totalAmount)} and gets an email.`
          : 'The customer gets an email about it.'}
      </ConfirmDialog>
    </div>
  )
}
