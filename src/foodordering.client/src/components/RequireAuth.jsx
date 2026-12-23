import { Navigate, useLocation } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'
import { homeFor } from '../utils'

export default function RequireAuth({ role, children }) {
  const { isLoggedIn, user } = useAuth()
  const location = useLocation()

  if (!isLoggedIn) {
    return <Navigate to="/login" replace state={{ from: location.pathname }} />
  }

  // wrong role: just send them to their own home page
  if (role && user.role !== role) {
    return <Navigate to={homeFor(user.role)} replace />
  }

  return children
}
