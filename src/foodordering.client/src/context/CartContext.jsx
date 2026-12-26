import { createContext, useCallback, useContext, useMemo } from 'react'
import useLocalStorage from '../hooks/useLocalStorage'
import { useAuth } from './AuthContext'
import { deliveryFeeFor } from '../utils'

const CartContext = createContext(null)

const emptyCart = { restaurantId: null, restaurantName: '', items: [] }

export function CartProvider({ children }) {
  const { user } = useAuth()
  const userId = user?.id

  // every user has their own cart: { userId: cart }. kept in localStorage so it survives refresh and logout
  const [carts, setCarts] = useLocalStorage('food-carts', {})
  const cart = (userId && carts[userId]) || emptyCart

  const setCart = useCallback(
    (update) => {
      if (!userId) return
      setCarts((prev) => ({ ...prev, [userId]: update(prev[userId] ?? emptyCart) }))
    },
    [userId, setCarts],
  )

  const addItem = useCallback(
    (restaurant, menuItem) => {
      const line = { menuItemId: menuItem.id, name: menuItem.name, price: menuItem.price, isVeg: menuItem.isVeg }

      setCart((prev) => {
        // cart holds items from one restaurant only
        if (prev.restaurantId && prev.restaurantId !== restaurant.id) {
          return { restaurantId: restaurant.id, restaurantName: restaurant.name, items: [{ ...line, quantity: 1 }] }
        }

        const existing = prev.items.find((i) => i.menuItemId === menuItem.id)
        const items = existing
          ? prev.items.map((i) => (i.menuItemId === menuItem.id ? { ...i, quantity: Math.min(i.quantity + 1, 20) } : i))
          : [...prev.items, { ...line, quantity: 1 }]

        return { restaurantId: restaurant.id, restaurantName: restaurant.name, items }
      })
    },
    [setCart],
  )

  const decreaseItem = useCallback(
    (menuItemId) => {
      setCart((prev) => {
        const items = prev.items
          .map((i) => (i.menuItemId === menuItemId ? { ...i, quantity: i.quantity - 1 } : i))
          .filter((i) => i.quantity > 0)

        return items.length === 0 ? emptyCart : { ...prev, items }
      })
    },
    [setCart],
  )

  const clearCart = useCallback(() => setCart(() => emptyCart), [setCart])

  const value = useMemo(() => {
    const itemCount = cart.items.reduce((sum, i) => sum + i.quantity, 0)
    const itemsTotal = cart.items.reduce((sum, i) => sum + i.price * i.quantity, 0)
    const deliveryFee = itemCount ? deliveryFeeFor(itemsTotal) : 0

    return {
      cart,
      addItem,
      decreaseItem,
      clearCart,
      getQuantity: (menuItemId) => cart.items.find((i) => i.menuItemId === menuItemId)?.quantity ?? 0,
      itemCount,
      itemsTotal,
      deliveryFee,
      total: itemsTotal + deliveryFee,
    }
  }, [cart, addItem, decreaseItem, clearCart])

  return <CartContext.Provider value={value}>{children}</CartContext.Provider>
}

// eslint-disable-next-line react-refresh/only-export-components
export const useCart = () => useContext(CartContext)
