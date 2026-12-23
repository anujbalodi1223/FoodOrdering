import { memo } from 'react'
import FoodImage from './FoodImage'
import QuantityControl from './QuantityControl'
import VegMark from './VegMark'
import { formatPrice } from '../utils'

function MenuItemRow({ item, quantity, onAdd, onRemove, closed }) {
  return (
    <div className={`menu-item ${item.isAvailable ? '' : 'unavailable'}`}>
      <div className="menu-item-info">
        <div className="menu-item-tags">
          <VegMark isVeg={item.isVeg} />
          {item.isBestseller && <span className="bestseller">★ Bestseller</span>}
        </div>
        <h4>{item.name}</h4>
        <strong className="menu-price">{formatPrice(item.price)}</strong>
        {item.description && <p className="muted small">{item.description}</p>}
        {!item.isAvailable && <p className="small sold-out">Not available right now</p>}
      </div>

      <div className="menu-item-side">
        <FoodImage src={item.imageUrl} alt={item.name} hint={item.category + ' ' + item.name} className="menu-thumb" />
        <QuantityControl
          quantity={quantity}
          onAdd={() => onAdd(item)}
          onRemove={() => onRemove(item.id)}
          disabled={!item.isAvailable || closed}
        />
      </div>
    </div>
  )
}

// a long menu re-renders on every add, memo keeps untouched rows as they are
export default memo(MenuItemRow)
