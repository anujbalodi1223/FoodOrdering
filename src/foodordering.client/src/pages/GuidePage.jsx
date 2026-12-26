import { Link } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'
import { DEMO_ADMIN, FREE_DELIVERY_ABOVE, formatPrice } from '../utils'

const userSteps = [
  ['Pick a restaurant', 'Browse restaurants, filter by cuisine or veg, and open one to see its menu.'],
  ['Fill your cart', 'Press ADD on the dishes you want. The cart holds items from one restaurant at a time.'],
  [
    'Place the order',
    `Log in, add your phone and address and place the order. Delivery is free above ${formatPrice(FREE_DELIVERY_ABOVE)}.`,
  ],
  ['Payment', 'The Razorpay window opens (test mode, no real money). Pay and the order is confirmed, close it and the order is cancelled.'],
  ['Track it live', 'The order page updates by itself: placed → paid → preparing → on the way → delivered. You also get emails.'],
  ['Changed your mind?', 'Cancel from the order page until the restaurant starts cooking. Paid orders are refunded.'],
]

const adminSteps = [
  ['Watch the numbers', 'The Dashboard shows revenue, orders today, active orders, a 7-day chart and top dishes.'],
  ['Run the kitchen', 'Open Orders, filter by status and move each order forward: Preparing → Out for delivery → Delivered. Customers get emails at each step.'],
  ['Add restaurants', 'Open Restaurants and press "+ Add restaurant". Add a photo, cuisine, delivery time and cost for two.'],
  ['Manage the menu', 'Open a restaurant\'s menu to add dishes with photos and prices, mark bestsellers, or hide a dish that ran out.'],
  ['Close for the day', 'Switch a restaurant to closed from the list. Customers can still see the menu but can\'t order.'],
]

function Steps({ steps }) {
  return (
    <ol className="guide-steps">
      {steps.map(([title, text]) => (
        <li key={title}>
          <strong>{title}</strong>
          <p>{text}</p>
        </li>
      ))}
    </ol>
  )
}

export default function GuidePage() {
  const { isAdmin, isLoggedIn } = useAuth()

  return (
    <div className="guide-page">
      <h1>How it works</h1>
      <p className="muted">FoodOrdering is a demo food delivery app built with microservices. Everything here is free to try.</p>

      <section className="guide-card">
        <h2>🍕 Ordering food</h2>
        <Steps steps={userSteps} />
        {!isLoggedIn && (
          <Link to="/register" className="btn">
            Create a free account
          </Link>
        )}
      </section>

      <section className="guide-card">
        <h2>🛠 Running the restaurants (admin)</h2>
        {!isAdmin && (
          <div className="demo-box inline">
            <div>
              <strong>Demo admin account</strong>
              <p>
                <code>{DEMO_ADMIN.email}</code> / <code>{DEMO_ADMIN.password}</code>
              </p>
            </div>
            {!isLoggedIn && (
              <Link to="/login" className="btn btn-outline btn-small">
                Log in
              </Link>
            )}
          </div>
        )}
        <Steps steps={adminSteps} />
        {isAdmin && (
          <div className="button-row">
            <Link to="/admin/orders" className="btn">
              Open orders
            </Link>
            <Link to="/admin" className="btn btn-outline">
              Dashboard
            </Link>
          </div>
        )}
      </section>

      <section className="guide-card">
        <h2>⚙️ Under the hood</h2>
        <p className="muted">
          React talks only to an Ocelot API gateway. Behind it: Identity (JWT login), Restaurant, Order, Payment and
          Notification services, each with its own database. Orders, payments and emails flow between them through
          RabbitMQ.
        </p>
      </section>
    </div>
  )
}
