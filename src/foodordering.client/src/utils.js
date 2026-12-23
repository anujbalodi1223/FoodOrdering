export const formatPrice = (amount) => `₹${Number(amount).toLocaleString('en-IN')}`

export const formatDateTime = (value) =>
  new Date(value).toLocaleString('en-IN', {
    day: 'numeric',
    month: 'short',
    hour: '2-digit',
    minute: '2-digit',
  })

export const formatTime = (value) =>
  new Date(value).toLocaleTimeString('en-IN', { hour: '2-digit', minute: '2-digit' })

export const plural = (count, word) => `${count} ${word}${count === 1 ? '' : 's'}`

export function timeAgo(value) {
  const mins = Math.round((Date.now() - new Date(value)) / 60000)
  if (mins < 1) return 'just now'
  if (mins < 60) return `${mins} min ago`
  const hours = Math.round(mins / 60)
  if (hours < 24) return `${hours} h ago`
  return formatDateTime(value)
}

// big emoji shown when a restaurant/dish has no photo yet
const CUISINE_EMOJI = [
  ['pizza', '🍕'],
  ['italian', '🍝'],
  ['biryani', '🍛'],
  ['mughlai', '🍢'],
  ['south', '🥞'],
  ['chinese', '🥡'],
  ['burger', '🍔'],
  ['fast', '🍟'],
  ['dessert', '🍰'],
  ['cafe', '☕'],
  ['north', '🍲'],
]

export function foodEmoji(text = '') {
  const t = text.toLowerCase()
  return CUISINE_EMOJI.find(([key]) => t.includes(key))?.[1] ?? '🍽'
}

export const ORDER_STATUS = {
  Pending: { label: 'Waiting for payment', short: 'Pending', tone: 'amber' },
  Paid: { label: 'Order confirmed', short: 'Confirmed', tone: 'blue' },
  Preparing: { label: 'Being prepared', short: 'Preparing', tone: 'purple' },
  OutForDelivery: { label: 'Out for delivery', short: 'On the way', tone: 'purple' },
  Delivered: { label: 'Delivered', short: 'Delivered', tone: 'green' },
  Cancelled: { label: 'Cancelled', short: 'Cancelled', tone: 'red' },
  PaymentFailed: { label: 'Payment failed', short: 'Payment failed', tone: 'red' },
}

export const statusInfo = (status) => ORDER_STATUS[status] ?? { label: status, short: status, tone: 'gray' }

export const isFinalStatus = (status) => ['Delivered', 'Cancelled', 'PaymentFailed'].includes(status)

// after login go back to the page that asked for it (cart, order, admin)
// admin starts on the dashboard, customers on the restaurant list
export const homeFor = (role) => (role === 'Admin' ? '/admin' : '/')

// go back to the page that asked for login, but only if that page is meant for this role
export function pageAfterLogin(from, role) {
  if (typeof from !== 'string') return homeFor(role)
  if (role === 'Admin') return from.startsWith('/admin') ? from : '/admin'
  return /^\/(cart|orders|my-orders|restaurants)/.test(from) ? from : '/'
}

// demo admin, created by IdentityService on first run
export const DEMO_ADMIN = { email: 'admin@foodordering.dev', password: 'Admin@123' }

export const FREE_DELIVERY_ABOVE = 499
export const DELIVERY_FEE = 40
export const deliveryFeeFor = (itemsTotal) => (itemsTotal >= FREE_DELIVERY_ABOVE ? 0 : DELIVERY_FEE)
