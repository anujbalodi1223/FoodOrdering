import { memo } from 'react'
import { Link } from 'react-router-dom'
import FoodImage from './FoodImage'
import { formatPrice } from '../utils'

function RestaurantCard({ restaurant: r }) {
  return (
    <Link to={`/restaurants/${r.id}`} className={`restaurant-card ${r.isOpen ? '' : 'closed'}`}>
      <div className="restaurant-card-top">
        <FoodImage src={r.imageUrl} alt={r.name} hint={r.cuisine} className="restaurant-card-img" />
        {!r.isOpen && <span className="closed-badge">Closed now</span>}
        <span className="time-badge">🕒 {r.deliveryTimeMins} min</span>
      </div>

      <div className="restaurant-card-body">
        <div className="restaurant-card-title">
          <h3>{r.name}</h3>
          <span className="rating">★ {r.rating.toFixed(1)}</span>
        </div>
        <p className="muted">{r.cuisine}</p>
        <div className="restaurant-card-footer">
          <span className="muted small">📍 {r.area}</span>
          <span className="muted small">{formatPrice(r.costForTwo)} for two</span>
        </div>
      </div>
    </Link>
  )
}

export default memo(RestaurantCard)
