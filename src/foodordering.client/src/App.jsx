import { lazy, Suspense, useCallback, useState } from 'react'
import { Navigate, Route, Routes, useLocation } from 'react-router-dom'
import Navbar from './components/Navbar'
import { useAuth } from './context/AuthContext'
import RequireAuth from './components/RequireAuth'
import NewOrderAlert from './components/NewOrderAlert'
import ErrorBoundary from './components/ErrorBoundary'
import IntroScreen from './components/IntroScreen'
import RestaurantsPage from './pages/RestaurantsPage'
import RestaurantMenuPage from './pages/RestaurantMenuPage'
import CartPage from './pages/CartPage'
import OrderStatusPage from './pages/OrderStatusPage'
import MyOrdersPage from './pages/MyOrdersPage'
import LoginPage from './pages/LoginPage'
import RegisterPage from './pages/RegisterPage'
import ForgotPasswordPage from './pages/ForgotPasswordPage'
import ResetPasswordPage from './pages/ResetPasswordPage'
import GuidePage from './pages/GuidePage'
import { EmptyState, Spinner } from './components/Status'

// admin pages lazy loaded, normal users never need them
const DashboardPage = lazy(() => import('./pages/DashboardPage'))
const AdminRestaurantsPage = lazy(() => import('./pages/AdminRestaurantsPage'))
const RestaurantFormPage = lazy(() => import('./pages/RestaurantFormPage'))
const AdminMenuPage = lazy(() => import('./pages/AdminMenuPage'))
const AdminOrdersPage = lazy(() => import('./pages/AdminOrdersPage'))

// no intro when coming from email links
const skipIntroOn = ['/reset-password', '/orders/']
const shouldShowIntro = (pathname) => !skipIntroOn.some((path) => pathname.startsWith(path))

const admin = (page) => <RequireAuth role="Admin">{page}</RequireAuth>
const user = (page) => <RequireAuth>{page}</RequireAuth>
const customer = (page) => <RequireAuth role="User">{page}</RequireAuth>

// admin has no use for the restaurant list as a home page
function HomePage() {
  const { isAdmin } = useAuth()
  return isAdmin ? <Navigate to="/admin" replace /> : <RestaurantsPage />
}

export default function App() {
  const location = useLocation()
  const [showIntro, setShowIntro] = useState(() => shouldShowIntro(location.pathname))

  const finishIntro = useCallback(() => setShowIntro(false), [])

  return (
    <>
      {showIntro && <IntroScreen onDone={finishIntro} />}
      <Navbar />
      {!showIntro && <NewOrderAlert />}
      <main className="container">
        <ErrorBoundary key={location.pathname}>
          <Suspense fallback={<Spinner />}>
            <Routes>
              <Route path="/" element={<HomePage />} />
              {/* same list, but admin can open it too (home "/" sends admin to the dashboard) */}
              <Route path="/restaurants" element={<RestaurantsPage />} />
              <Route path="/restaurants/:id" element={<RestaurantMenuPage />} />
              <Route path="/cart" element={customer(<CartPage />)} />
              <Route path="/login" element={<LoginPage />} />
              <Route path="/register" element={<RegisterPage />} />
              <Route path="/forgot-password" element={<ForgotPasswordPage />} />
              <Route path="/reset-password" element={<ResetPasswordPage />} />
              <Route path="/guide" element={<GuidePage />} />

              <Route path="/orders/:orderNumber" element={user(<OrderStatusPage />)} />
              <Route path="/my-orders" element={customer(<MyOrdersPage />)} />

              <Route path="/admin" element={admin(<DashboardPage />)} />
              <Route path="/admin/orders" element={admin(<AdminOrdersPage />)} />
              <Route path="/admin/restaurants" element={admin(<AdminRestaurantsPage />)} />
              <Route path="/admin/restaurants/new" element={admin(<RestaurantFormPage />)} />
              <Route path="/admin/restaurants/:id/edit" element={admin(<RestaurantFormPage />)} />
              <Route path="/admin/restaurants/:id/menu" element={admin(<AdminMenuPage />)} />

              <Route path="*" element={<EmptyState icon="🤔" title="Page not found" />} />
            </Routes>
          </Suspense>
        </ErrorBoundary>
      </main>
    </>
  )
}
