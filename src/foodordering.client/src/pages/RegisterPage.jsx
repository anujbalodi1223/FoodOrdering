import { useState } from 'react'
import { Link, Navigate, useLocation } from 'react-router-dom'
import { getErrorMessage } from '../api/client'
import { useAuth } from '../context/AuthContext'
import { useToast } from '../context/ToastContext'
import { ErrorBox } from '../components/Status'
import { pageAfterLogin } from '../utils'

export default function RegisterPage() {
  const { register, isLoggedIn, user } = useAuth()
  const { showToast } = useToast()
  const location = useLocation()

  const [form, setForm] = useState({ name: '', email: '', phone: '', password: '', confirmPassword: '' })
  const [submitting, setSubmitting] = useState(false)
  const [error, setError] = useState('')

  const from = location.state?.from

  if (isLoggedIn) return <Navigate to={pageAfterLogin(from, user?.role)} replace />

  const handleChange = (e) => setForm({ ...form, [e.target.name]: e.target.value })

  const handleSubmit = async (e) => {
    e.preventDefault()

    if (form.password !== form.confirmPassword) {
      setError('Passwords do not match.')
      return
    }

    setSubmitting(true)
    setError('')
    try {
      const { name, email, phone, password } = form
      await register({ name, email, phone: phone || null, password })
      showToast('Account created. You are logged in.')
    } catch (err) {
      setError(getErrorMessage(err))
      setSubmitting(false)
    }
  }

  return (
    <div className="auth-page">
      <h1>Create an account</h1>
      <p className="muted">Save your address and track every order.</p>

      <form className="form-card" onSubmit={handleSubmit}>
        <ErrorBox message={error} />

        <label>
          Full name
          <input name="name" value={form.name} onChange={handleChange} required maxLength={100} />
        </label>

        <div className="form-row two">
          <label>
            Email
            <input name="email" type="email" value={form.email} onChange={handleChange} required maxLength={150} />
          </label>
          <label>
            Phone <span className="muted small">(optional)</span>
            <input name="phone" type="tel" value={form.phone} onChange={handleChange} maxLength={20} />
          </label>
        </div>

        <div className="form-row two">
          <label>
            Password
            <input
              name="password"
              type="password"
              value={form.password}
              onChange={handleChange}
              required
              minLength={6}
            />
          </label>
          <label>
            Confirm password
            <input
              name="confirmPassword"
              type="password"
              value={form.confirmPassword}
              onChange={handleChange}
              required
            />
          </label>
        </div>

        <button className="btn btn-block" type="submit" disabled={submitting}>
          {submitting ? 'Creating account...' : 'Sign up'}
        </button>

        <p className="muted small center">
          Already have an account?{' '}
          <Link to="/login" state={location.state} className="text-link">
            Log in
          </Link>
        </p>
      </form>
    </div>
  )
}
