import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { getErrorMessage, ordersApi } from '../api/client'
import { useCart } from '../context/CartContext'
import { useAuth } from '../context/AuthContext'
import { useToast } from '../context/ToastContext'
import useLocalStorage from '../hooks/useLocalStorage'
import QuantityControl from '../components/QuantityControl'
import VegMark from '../components/VegMark'
import { EmptyState, ErrorBox } from '../components/Status'
import { FREE_DELIVERY_ABOVE, formatPrice } from '../utils'

export default function CartPage() {
  const { cart, addItem, decreaseItem, clearCart, itemsTotal, deliveryFee, total } = useCart()
  const { user, isLoggedIn, isAdmin } = useAuth()
  const { showToast } = useToast()
  const navigate = useNavigate()

  // remember the last address so next order is one click
  const [saved, setSaved] = useLocalStorage('food-delivery', { phone: '', address: '' })
  const [form, setForm] = useState({
    phone: saved.phone || user?.phone || '',
    deliveryAddress: saved.address,
    note: '',
  })
  const [placing, setPlacing] = useState(false)
  const [error, setError] = useState('')

  if (cart.items.length === 0) {
    return (
      <EmptyState icon="🛒" title="Your cart is empty">
        <p>Add something tasty from a restaurant to get started.</p>
        <Link to="/" className="btn">
          Browse restaurants
        </Link>
      </EmptyState>
    )
  }

  const restaurant = { id: cart.restaurantId, name: cart.restaurantName }
  const leftForFree = FREE_DELIVERY_ABOVE - itemsTotal

  const handleChange = (e) => setForm({ ...form, [e.target.name]: e.target.value })

  const handleSubmit = async (e) => {
    e.preventDefault()
    setPlacing(true)
    setError('')

    try {
      const order = await ordersApi.place({
        restaurantId: cart.restaurantId,
        phone: form.phone,
        deliveryAddress: form.deliveryAddress,
        note: form.note || null,
        items: cart.items.map((i) => ({ menuItemId: i.menuItemId, quantity: i.quantity })),
      })

      setSaved({ phone: form.phone, address: form.deliveryAddress })
      clearCart()
      showToast(`Order ${order.orderNumber} placed!`)
      navigate(`/orders/${order.orderNumber}`)
    } catch (err) {
      setError(getErrorMessage(err))
      setPlacing(false)
    }
  }

  return (
    <div className="cart-layout">
      <section className="panel">
        <div className="cart-head">
          <div>
            <span className="muted small">Ordering from</span>
            <h2>
              <Link to={`/restaurants/${cart.restaurantId}`}>{cart.restaurantName}</Link>
            </h2>
          </div>
          <button type="button" className="link-btn" onClick={clearCart}>
            Clear cart
          </button>
        </div>

        {cart.items.map((item) => (
          <div key={item.menuItemId} className="cart-row">
            <VegMark isVeg={item.isVeg} />
            <span className="cart-item-name">{item.name}</span>
            <QuantityControl
              quantity={item.quantity}
              onAdd={() => addItem(restaurant, { id: item.menuItemId, name: item.name, price: item.price, isVeg: item.isVeg })}
              onRemove={() => decreaseItem(item.menuItemId)}
            />
            <span className="cart-line-total">{formatPrice(item.price * item.quantity)}</span>
          </div>
        ))}

        <div className="bill">
          <h4>Bill details</h4>
          <div className="bill-row">
            <span>Item total</span>
            <span>{formatPrice(itemsTotal)}</span>
          </div>
          <div className="bill-row">
            <span>Delivery fee</span>
            <span>{deliveryFee === 0 ? <span className="free">FREE</span> : formatPrice(deliveryFee)}</span>
          </div>
          {leftForFree > 0 && (
            <p className="free-hint">Add {formatPrice(leftForFree)} more for free delivery 🎉</p>
          )}
          <div className="bill-row total">
            <span>To pay</span>
            <span>{formatPrice(total)}</span>
          </div>
        </div>
      </section>

      <section className="panel checkout-panel">
        <h2>Delivery details</h2>

        {!isLoggedIn ? (
          <div className="login-prompt">
            <p>Log in to place your order. Your cart will still be here.</p>
            <Link to="/login" state={{ from: '/cart' }} className="btn btn-block">
              Log in
            </Link>
            <Link to="/register" state={{ from: '/cart' }} className="btn btn-outline btn-block">
              Create an account
            </Link>
          </div>
        ) : isAdmin ? (
          <p className="notice-box">You're logged in as admin. Log in with a customer account to place orders.</p>
        ) : (
          <form onSubmit={handleSubmit}>
            <ErrorBox message={error} />

            <div className="booking-as">
              <span className="muted small">Ordering as</span>
              <strong>{user.name}</strong>
              <span className="muted small">{user.email}</span>
            </div>

            <label>
              Phone
              <input name="phone" type="tel" value={form.phone} onChange={handleChange} required maxLength={20} placeholder="98765 43210" />
            </label>

            <label>
              Delivery address
              <textarea
                name="deliveryAddress"
                rows={3}
                value={form.deliveryAddress}
                onChange={handleChange}
                required
                maxLength={300}
                placeholder="House no, street, area, city"
              />
            </label>

            <label>
              Note for the restaurant <span className="muted small">(optional)</span>
              <input name="note" value={form.note} onChange={handleChange} maxLength={200} placeholder="Less spicy, no onions..." />
            </label>

            <p className="muted small">Demo payment: orders above ₹2,000 fail on purpose, so you can see what happens.</p>

            <button className="btn btn-block" type="submit" disabled={placing}>
              {placing ? 'Placing order...' : `Place order · ${formatPrice(total)}`}
            </button>
          </form>
        )}
      </section>
    </div>
  )
}
