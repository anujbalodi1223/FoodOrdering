import axios from 'axios'

// relative urls: Vite forwards /api and /uploads to the gateway in dev
const api = axios.create({ timeout: 10000 })

export const AUTH_STORAGE_KEY = 'food-auth'

// read token on load so user stays logged in after refresh
let authToken = readSavedToken()
let onUnauthorized = null

function readSavedToken() {
  try {
    const saved = JSON.parse(localStorage.getItem(AUTH_STORAGE_KEY))
    if (!saved?.token || new Date(saved.expiresAt) <= new Date()) return null
    return saved.token
  } catch {
    return null
  }
}

export function setAuthToken(token) {
  authToken = token
}

export function setUnauthorizedHandler(handler) {
  onUnauthorized = handler
}

api.interceptors.request.use((config) => {
  if (authToken) {
    config.headers.Authorization = `Bearer ${authToken}`
  }
  return config
})

api.interceptors.response.use(
  (res) => res,
  (err) => {
    if (err?.response?.status === 401 && err.config?.headers?.Authorization && onUnauthorized) {
      onUnauthorized()
    }
    return Promise.reject(err)
  },
)

const data = (res) => res.data

export const authApi = {
  login: (payload) => api.post('/api/auth/login', payload).then(data),
  register: (payload) => api.post('/api/auth/register', payload).then(data),
  me: () => api.get('/api/auth/me').then(data),
  forgotPassword: (email) => api.post('/api/auth/forgot-password', { email }).then(data),
  resetPassword: (token, newPassword) => api.post('/api/auth/reset-password', { token, newPassword }),
  stats: () => api.get('/api/auth/stats').then(data),
}

export const restaurantsApi = {
  getAll: (search) => api.get('/api/restaurants', { params: search ? { search } : {} }).then(data),
  getById: (id) => api.get(`/api/restaurants/${id}`).then(data),
  create: (payload) => api.post('/api/restaurants', payload).then(data),
  update: (id, payload) => api.put(`/api/restaurants/${id}`, payload).then(data),
  setOpen: (id, isOpen) => api.patch(`/api/restaurants/${id}/open`, null, { params: { isOpen } }),
  addMenuItem: (id, payload) => api.post(`/api/restaurants/${id}/menu`, payload).then(data),
  updateMenuItem: (id, itemId, payload) => api.put(`/api/restaurants/${id}/menu/${itemId}`, payload).then(data),
  deleteMenuItem: (id, itemId) => api.delete(`/api/restaurants/${id}/menu/${itemId}`),
  uploadImage: (file) => {
    const form = new FormData()
    form.append('file', file)
    return api.post('/api/restaurants/images', form, { timeout: 30000 }).then((res) => res.data.url)
  },
}

export const ordersApi = {
  place: (payload) => api.post('/api/orders', payload).then(data),
  getMine: () => api.get('/api/orders/mine').then(data),
  getByNumber: (orderNumber) => api.get(`/api/orders/${orderNumber}`).then(data),
  cancel: (orderNumber) => api.post(`/api/orders/${orderNumber}/cancel`).then(data),
}

export const paymentsApi = {
  checkout: (orderNumber) => api.post(`/api/payments/${orderNumber}/checkout`).then(data),
  verify: (orderNumber, payload) => api.post(`/api/payments/${orderNumber}/verify`, payload),
}

export const adminApi = {
  orders: (status) => api.get('/api/admin/orders', { params: status ? { status } : {} }).then(data),
  advance: (orderNumber) => api.post(`/api/admin/orders/${orderNumber}/advance`).then(data),
  dashboard: () =>
    api
      .get('/api/admin/orders/dashboard', { params: { utcOffsetMinutes: -new Date().getTimezoneOffset() } })
      .then(data),
}

export function getErrorMessage(err) {
  const body = err?.response?.data
  if (typeof body === 'string' && body) return body
  if (body?.detail) return body.detail
  if (body?.errors) return Object.values(body.errors).flat().join(' ')
  if (body?.title) return body.title
  if (err?.response?.status === 401) return 'Please log in to continue.'
  if (err?.response?.status === 403) return "You don't have permission to do that."
  if (err?.response?.status === 429) return 'Too many attempts. Please wait a few minutes and try again.'
  if (err?.response?.status === 502 || err?.response?.status === 503)
    return 'This service is not reachable right now. Is it running?'
  if (!err?.response) return 'Cannot reach the server. Is the gateway running?'
  return 'Something went wrong. Please try again.'
}
