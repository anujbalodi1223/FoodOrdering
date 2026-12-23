import { useCallback, useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { getErrorMessage, ordersApi } from '../api/client'
import { useAuth } from '../context/AuthContext'
import { useToast } from '../context/ToastContext'
import OrderTimeline from '../components/OrderTimeline'
import StatusPill from '../components/StatusPill'
import ConfirmDialog from '../components/ConfirmDialog'
import { ErrorBox, Spinner } from '../components/Status'
import { formatDateTime, formatPrice, isFinalStatus, statusInfo } from '../utils'

const POLL_MS = 3000

export default function OrderStatusPage() {
  const { orderNumber } = useParams()
  const { isAdmin } = useAuth()
  const { showToast } = useToast()

  const [order, setOrder] = useState(null)
  const [error, setError] = useState('')
  const [confirmOpen, setConfirmOpen] = useState(false)
  const [cancelling, setCancelling] = useState(false)

  const load = useCallback(() => ordersApi.getByNumber(orderNumber), [orderNumber])

  // payment and kitchen updates happen in other services, so keep checking until the order is finished
  useEffect(() => {
    let timer
    let stopped = false

    const check = async () => {
      try {
        const data = await load()
        if (stopped) return
        setOrder(data)
        if (!isFinalStatus(data.status)) timer = setTimeout(check, POLL_MS)
      } catch (err) {
        if (!stopped) setError(getErrorMessage(err))
      }
    }

    check()
    return () => {
      stopped = true
      clearTimeout(timer)
    }
  }, [load])

  const cancelOrder = async () => {
    setCancelling(true)
    try {
      setOrder(await ordersApi.cancel(orderNumber))
      showToast('Order cancelled')
      setConfirmOpen(false)
    } catch (err) {
      showToast(getErrorMessage(err), 'error')
    } finally {
      setCancelling(false)
    }
  }

  if (error) return <ErrorBox message={error} />
  if (!order) return <Spinner text="Loading your order..." />

  const info = statusInfo(order.status)
  const failed = order.status === 'Cancelled' || order.status === 'PaymentFailed'

  return (
    <div className="order-page">
      <Link to={isAdmin ? '/admin/orders' : '/my-orders'} className="back-link">
        ← {isAdmin ? 'All orders' : 'My orders'}
      </Link>

      <section className={`order-hero ${failed ? 'failed' : order.status === 'Delivered' ? 'done' : ''}`}>
        <div>
          <span className="muted small">Order {order.orderNumber}</span>
          <h1>{info.label}</h1>
          {order.status === 'Pending' && <p className="muted">Processing your payment, this takes a few seconds...</p>}
          {order.failureReason && <p className="sold-out">{order.failureReason}</p>}
          {order.status === 'Cancelled' && order.paidAt && (
            <p className="muted">Your refund of {formatPrice(order.totalAmount)} has been started.</p>
          )}
        </div>
        <StatusPill status={order.status} />
      </section>

      {!failed && <OrderTimeline order={order} />}

      <div className="order-grid">
        <section className="panel">
          <h3>{order.restaurantName}</h3>
          <p className="muted small">Placed {formatDateTime(order.createdAt)}</p>

          {order.items.map((item) => (
            <div key={item.menuItemId} className="bill-row">
              <span>
                {item.name} <span className="muted">× {item.quantity}</span>
              </span>
              <span>{formatPrice(item.lineTotal)}</span>
            </div>
          ))}

          <div className="bill">
            <div className="bill-row">
              <span>Item total</span>
              <span>{formatPrice(order.itemsTotal)}</span>
            </div>
            <div className="bill-row">
              <span>Delivery fee</span>
              <span>{order.deliveryFee === 0 ? <span className="free">FREE</span> : formatPrice(order.deliveryFee)}</span>
            </div>
            <div className="bill-row total">
              <span>{order.paidAt ? 'Paid' : 'Total'}</span>
              <span>{formatPrice(order.totalAmount)}</span>
            </div>
          </div>
        </section>

        <section className="panel">
          <h3>Delivery</h3>
          <p>
            <strong>{order.customerName}</strong>
            <br />
            <span className="muted">{order.phone}</span>
          </p>
          <p>{order.deliveryAddress}</p>
          {order.note && <p className="note-box">📝 {order.note}</p>}

          {order.canCancel && (
            <div className="cancel-section">
              <p className="muted small">You can cancel until the restaurant starts cooking.</p>
              <button type="button" className="btn btn-danger-outline" onClick={() => setConfirmOpen(true)}>
                Cancel order
              </button>
            </div>
          )}
        </section>
      </div>

      <ConfirmDialog
        open={confirmOpen}
        title="Cancel this order?"
        confirmLabel="Yes, cancel order"
        busy={cancelling}
        busyLabel="Cancelling..."
        onConfirm={cancelOrder}
        onClose={() => setConfirmOpen(false)}
      >
        {order.paidAt
          ? `You'll get a full refund of ${formatPrice(order.totalAmount)}.`
          : 'The restaurant will not prepare this order.'}
      </ConfirmDialog>
    </div>
  )
}
