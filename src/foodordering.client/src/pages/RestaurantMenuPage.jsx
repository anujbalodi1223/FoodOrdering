import { useCallback, useMemo, useState } from 'react'
import { Link, useParams, useLocation, useNavigate } from 'react-router-dom'
import { restaurantsApi } from '../api/client'
import useFetch from '../hooks/useFetch'
import { useCart } from '../context/CartContext'
import { useAuth } from '../context/AuthContext'
import { useToast } from '../context/ToastContext'
import FoodImage from '../components/FoodImage'
import MenuItemRow from '../components/MenuItemRow'
import ConfirmDialog from '../components/ConfirmDialog'
import { EmptyState, ErrorBox, Spinner } from '../components/Status'
import { formatPrice, plural } from '../utils'

export default function RestaurantMenuPage() {
  const { id } = useParams()
  const fetchRestaurant = useCallback(() => restaurantsApi.getById(id), [id])
  const { data: restaurant, loading, error, reload } = useFetch(fetchRestaurant)

  const { cart, addItem, decreaseItem, getQuantity, itemCount, itemsTotal } = useCart()
  const { isAdmin, isLoggedIn } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const { showToast } = useToast()

  const [vegOnly, setVegOnly] = useState(false)
  const [pendingItem, setPendingItem] = useState(null)

  const restaurantRef = useMemo(() => (restaurant ? { id: restaurant.id, name: restaurant.name } : null), [restaurant])

  // adding from another restaurant asks first, because the cart would be replaced
  const handleAdd = useCallback(
    (item) => {
      // cart needs an account, so ask to log in first
      if (!isLoggedIn) {
        navigate('/login', { state: { from: location.pathname, notice: 'Please log in to add items to your cart.' } })
        return
      }
      if (cart.restaurantId && cart.restaurantId !== restaurantRef.id) {
        setPendingItem(item)
        return
      }
      addItem(restaurantRef, item)
    },
    [isLoggedIn, navigate, location.pathname, cart.restaurantId, restaurantRef, addItem],
  )

  const confirmReplace = () => {
    addItem(restaurantRef, pendingItem)
    setPendingItem(null)
    showToast('Cart updated with items from ' + restaurantRef.name)
  }

  // { "Main Course": [...], "Breads": [...] }
  const menuByCategory = useMemo(() => {
    if (!restaurant) return []
    const groups = {}
    for (const item of restaurant.menu) {
      if (vegOnly && !item.isVeg) continue
      ;(groups[item.category] ||= []).push(item)
    }
    return Object.entries(groups)
  }, [restaurant, vegOnly])

  if (loading && !restaurant) return <Spinner />
  if (error) return <ErrorBox message={error} onRetry={reload} />

  const showCartBar = itemCount > 0 && cart.restaurantId === restaurant.id

  return (
    <div className="menu-page">
      <Link to="/restaurants" className="back-link">
        ← All restaurants
      </Link>

      <section className="restaurant-hero">
        <FoodImage src={restaurant.imageUrl} alt={restaurant.name} hint={restaurant.cuisine} className="restaurant-hero-img" />
        <div className="restaurant-hero-info">
          <h1>{restaurant.name}</h1>
          <p className="muted">{restaurant.cuisine}</p>
          {restaurant.description && <p>{restaurant.description}</p>}
          <div className="meta">
            <span className="rating">★ {restaurant.rating.toFixed(1)}</span>
            <span>🕒 {restaurant.deliveryTimeMins} min</span>
            <span>📍 {restaurant.area}</span>
            <span>{formatPrice(restaurant.costForTwo)} for two</span>
          </div>
          {!restaurant.isOpen && <p className="closed-note">This restaurant is closed right now. You can still look at the menu.</p>}
          {isAdmin && (
            <div className="button-row">
              <Link to={`/admin/restaurants/${restaurant.id}/menu`} className="btn btn-small">
                Manage menu
              </Link>
              <Link to={`/admin/restaurants/${restaurant.id}/edit`} className="btn btn-outline btn-small">
                Edit restaurant
              </Link>
            </div>
          )}
        </div>
      </section>

      <div className="menu-toolbar">
        <h2>Menu</h2>
        <label className="toggle">
          <input type="checkbox" checked={vegOnly} onChange={(e) => setVegOnly(e.target.checked)} />
          <span className="toggle-track" />
          Veg only
        </label>
      </div>

      {menuByCategory.length === 0 && <EmptyState icon="🥗" title="Nothing here yet" />}

      <div className="menu-layout">
        {menuByCategory.length > 1 && (
          <nav className="category-nav">
            {menuByCategory.map(([category, items]) => (
              <a key={category} href={`#cat-${category}`}>
                {category} <small>{items.length}</small>
              </a>
            ))}
          </nav>
        )}

        <div className="menu-list">
          {menuByCategory.map(([category, items]) => (
            <section key={category} id={`cat-${category}`} className="menu-section">
              <h3>
                {category} <small className="muted">({items.length})</small>
              </h3>
              {items.map((item) => (
                <MenuItemRow
                  key={item.id}
                  item={item}
                  quantity={getQuantity(item.id)}
                  onAdd={handleAdd}
                  onRemove={decreaseItem}
                  closed={!restaurant.isOpen || isAdmin}
                />
              ))}
            </section>
          ))}
        </div>
      </div>

      {showCartBar && (
        <div className="cart-bar">
          <span>
            {plural(itemCount, 'item')} · {formatPrice(itemsTotal)}
          </span>
          <Link to="/cart" className="cart-bar-btn">
            View cart →
          </Link>
        </div>
      )}

      <ConfirmDialog
        open={!!pendingItem}
        icon="🛒"
        title="Start a new cart?"
        confirmLabel="Yes, start fresh"
        cancelLabel="No, keep it"
        onConfirm={confirmReplace}
        onClose={() => setPendingItem(null)}
      >
        Your cart has items from <strong>{cart.restaurantName}</strong>. Adding this will remove them.
      </ConfirmDialog>
    </div>
  )
}
