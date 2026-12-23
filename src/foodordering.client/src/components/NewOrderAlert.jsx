import { useCallback, useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { adminApi, ordersApi } from '../api/client'
import { useAuth } from '../context/AuthContext'
import ConfirmDialog from './ConfirmDialog'
import { formatPrice, isFinalStatus } from '../utils'

const CHECK_EVERY_MS = 20000
const DAY_MS = 24 * 60 * 60 * 1000

// one popup per new order, like an announcement.
// admin: new orders from customers. customer: their own order that is still on the way.
// the time of the last order shown is kept per user in localStorage
export default function NewOrderAlert() {
  const { user, isLoggedIn, isAdmin } = useAuth()
  const navigate = useNavigate()
  const [orders, setOrders] = useState([])

  const storageKey = user ? `food-seen-orders-${user.id}` : null

  const readSeen = useCallback(() => {
    try {
      const saved = localStorage.getItem(storageKey)
      // first time on this browser: only count orders from the last day
      return saved ? Number(saved) : Date.now() - DAY_MS
    } catch {
      return Date.now() - DAY_MS
    }
  }, [storageKey])

  const saveSeen = useCallback(
    (order) => {
      try {
        localStorage.setItem(storageKey, String(new Date(order.createdAt).getTime()))
      } catch {
        // ignore
      }
    },
    [storageKey],
  )

  useEffect(() => {
    if (!isLoggedIn) return
    let ignore = false

    const check = async () => {
      try {
        const list = isAdmin ? await adminApi.orders() : await ordersApi.getMine()
        const seen = readSeen()
        const fresh = list
          .filter((o) => new Date(o.createdAt).getTime() > seen)
          .filter((o) => isAdmin || !isFinalStatus(o.status))
          .sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt))
        if (ignore || fresh.length === 0) return

        // customer already looking at that order: no need to tell them
        if (!isAdmin && window.location.pathname === `/orders/${fresh[0].orderNumber}`) {
          saveSeen(fresh[0])
          return
        }
        setOrders(fresh)
      } catch {
        // not important enough to show an error
      }
    }

    check()
    // admin keeps getting told about new orders while the app is open
    const timer = isAdmin ? setInterval(check, CHECK_EVERY_MS) : null
    return () => {
      ignore = true
      if (timer) clearInterval(timer)
    }
  }, [isLoggedIn, isAdmin, readSeen, saveSeen])

  const markSeen = () => {
    saveSeen(orders[0])
    setOrders([])
  }

  const open = () => {
    const target = isAdmin ? '/admin/orders' : `/orders/${orders[0].orderNumber}`
    markSeen()
    navigate(target)
  }

  if (!isLoggedIn || orders.length === 0) return null
  const latest = orders[0]

  return (
    <ConfirmDialog
      open
      tone="primary"
      icon="🛎️"
      title={isAdmin ? (orders.length === 1 ? 'New order received' : `${orders.length} new orders received`) : 'Your recent order'}
      confirmLabel={isAdmin ? 'Check orders' : 'Track order'}
      cancelLabel="Later"
      onConfirm={open}
      onClose={markSeen}
    >
      {isAdmin ? (
        <p>
          <strong>{latest.orderNumber}</strong> from {latest.customerName} at {latest.restaurantName} for{' '}
          {formatPrice(latest.totalAmount)}.
          {orders.length > 1 && ` And ${orders.length - 1} more since you last checked.`}
        </p>
      ) : (
        <p>
          Your order <strong>{latest.orderNumber}</strong> from {latest.restaurantName} was placed recently. Check
          where it is now.
        </p>
      )}
    </ConfirmDialog>
  )
}
