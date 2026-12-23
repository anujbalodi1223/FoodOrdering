import { startTransition, useState } from 'react'
import { NavLink, useNavigate } from 'react-router-dom'
import ConfirmDialog from './ConfirmDialog'
import { useAuth } from '../context/AuthContext'
import { useCart } from '../context/CartContext'

export default function Navbar() {
  const { user, isLoggedIn, isAdmin, logout } = useAuth()
  const { itemCount, clearCart } = useCart()
  const [askLogout, setAskLogout] = useState(false)
  const navigate = useNavigate()

  const handleLogout = () => {
    setAskLogout(false)
    // router navigates inside a transition, so log out in the same one.
    // otherwise the current login-only page sees "logged out" first and jumps to /login
    navigate('/')
    startTransition(() => {
      clearCart()
      logout()
    })
  }

  return (
    <header className="navbar">
      <div className="navbar-inner">
        <NavLink to="/" className="brand">
          <span className="brand-icon">🍽</span>food<span className="brand-accent">ordering</span>
        </NavLink>

        <nav>
          <NavLink to="/" end>
            Restaurants
          </NavLink>
          <NavLink to="/guide">How it works</NavLink>

          {isLoggedIn && !isAdmin && <NavLink to="/my-orders">My orders</NavLink>}

          {isAdmin && (
            <>
              <NavLink to="/admin" end>
                Dashboard
              </NavLink>
              <NavLink to="/admin/orders">Orders</NavLink>
              <NavLink to="/admin/restaurants">Manage menu</NavLink>
            </>
          )}

          {!isAdmin && (
            <NavLink to="/cart" className="nav-cart">
              🛒 Cart
              {itemCount > 0 && <span className="cart-count">{itemCount}</span>}
            </NavLink>
          )}

          {isLoggedIn ? (
            <>
              <span className="nav-user" title={user.email}>
                {user.name.split(' ')[0]}
                {isAdmin && <span className="role-tag">Admin</span>}
              </span>
              <button type="button" className="nav-logout" onClick={() => setAskLogout(true)}>
                Log out
              </button>
            </>
          ) : (
            <>
              <NavLink to="/login">Log in</NavLink>
              <NavLink to="/register" className="nav-cta">
                Sign up
              </NavLink>
            </>
          )}
        </nav>
      </div>
      <ConfirmDialog
        open={askLogout}
        icon="👋"
        title="Log out?"
        confirmLabel="Yes, log out"
        cancelLabel="No"
        onConfirm={handleLogout}
        onClose={() => setAskLogout(false)}
      >
        Your cart will be cleared.
      </ConfirmDialog>
    </header>
  )
}
