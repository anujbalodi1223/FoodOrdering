import { useCallback, useMemo } from 'react'
import { Link } from 'react-router-dom'
import { adminApi, authApi } from '../api/client'
import useFetch from '../hooks/useFetch'
import { ErrorBox, Spinner } from '../components/Status'
import StatusPill from '../components/StatusPill'
import { formatPrice, plural } from '../utils'

const shortDay = (date) =>
  new Date(`${date}T00:00:00`).toLocaleDateString('en-IN', { weekday: 'short', day: 'numeric' })

function StatTile({ label, value, note, icon }) {
  return (
    <div className="stat-tile">
      <span>
        {icon} {label}
      </span>
      <strong>{value}</strong>
      {note && <small>{note}</small>}
    </div>
  )
}

function RevenueChart({ days }) {
  const max = Math.max(...days.map((d) => d.revenue), 1)

  return (
    <div className="bar-chart" role="img" aria-label="Revenue per day for the last 7 days">
      {days.map((d) => (
        <div key={d.date} className="bar-col">
          <div className="bar-track">
            <div className="bar" style={{ height: `${(d.revenue / max) * 100}%` }}>
              <span className="bar-tip">
                <strong>{formatPrice(d.revenue)}</strong>
                {plural(d.orders, 'order')} · {shortDay(d.date)}
              </span>
            </div>
          </div>
          <span className="bar-label">{shortDay(d.date)}</span>
        </div>
      ))}
    </div>
  )
}

// user stats come from IdentityService; if it's down the dashboard still works
const loadDashboard = async () => {
  const [orders, users] = await Promise.all([adminApi.dashboard(), authApi.stats().catch(() => null)])
  return { ...orders, users }
}

export default function DashboardPage() {
  const fetcher = useCallback(loadDashboard, [])
  const { data, loading, error, reload } = useFetch(fetcher)

  const restaurants = data?.restaurants
  const maxRestaurant = useMemo(() => Math.max(...(restaurants ?? []).map((r) => r.revenue), 1), [restaurants])

  if (loading && !data) return <Spinner text="Loading dashboard..." />
  if (error) return <ErrorBox message={error} onRetry={reload} />

  const week = data.last7Days.reduce((sum, d) => sum + d.revenue, 0)

  return (
    <div className="dashboard">
      <div className="dashboard-head">
        <div>
          <h1>Dashboard</h1>
          <p className="muted">Orders and revenue across all restaurants.</p>
        </div>
        <div className="dashboard-actions">
          <button type="button" className="btn btn-outline" onClick={reload} disabled={loading}>
            {loading ? 'Refreshing...' : '↻ Refresh'}
          </button>
          <Link to="/admin/orders?status=Active" className="btn">
            Active orders ({data.activeOrders})
          </Link>
        </div>
      </div>

      <div className="stat-grid">
        <StatTile icon="💰" label="Total revenue" value={formatPrice(data.totalRevenue)} note={`${formatPrice(week)} this week`} />
        <StatTile icon="🧾" label="Orders today" value={data.ordersToday} note={`${formatPrice(data.revenueToday)} today`} />
        <StatTile icon="🔥" label="Active orders" value={data.activeOrders} note="paid, preparing or on the way" />
        <StatTile
          icon="👥"
          label="Customers"
          value={data.users ? data.users.totalUsers : '–'}
          note={data.users ? `${data.users.newThisWeek} new this week` : `avg order ${formatPrice(data.averageOrderValue)}`}
        />
      </div>

      <div className="dashboard-row">
        <section className="panel">
          <h3>Revenue, last 7 days</h3>
          <RevenueChart days={data.last7Days} />
        </section>

        <section className="panel">
          <h3>Top dishes</h3>
          {data.topItems.length === 0 ? (
            <p className="muted">No paid orders yet.</p>
          ) : (
            <ol className="top-list">
              {data.topItems.map((item) => (
                <li key={item.name}>
                  <span>{item.name}</span>
                  <span className="muted small">{plural(item.quantity, 'plate')}</span>
                  <strong>{formatPrice(item.revenue)}</strong>
                </li>
              ))}
            </ol>
          )}
        </section>
      </div>

      <div className="dashboard-row">
        <section className="panel">
          <h3>Revenue by restaurant</h3>
          {data.restaurants.length === 0 ? (
            <p className="muted">No paid orders yet.</p>
          ) : (
            <div className="hbar-list">
              {data.restaurants.map((r) => (
                <div key={r.restaurantName} className="hbar-row">
                  <div className="hbar-text">
                    <span>{r.restaurantName}</span>
                    <strong>{formatPrice(r.revenue)}</strong>
                  </div>
                  <div className="hbar-track">
                    <div className="hbar" style={{ width: `${(r.revenue / maxRestaurant) * 100}%` }} />
                  </div>
                  <small className="muted">{plural(r.orders, 'order')}</small>
                </div>
              ))}
            </div>
          )}
        </section>

        <section className="panel">
          <h3>Orders by status</h3>
          {data.byStatus.length === 0 ? (
            <p className="muted">No orders yet.</p>
          ) : (
            <div className="status-counts">
              {data.byStatus.map((s) => (
                <Link key={s.status} to={`/admin/orders?status=${s.status}`} className="status-count">
                  <StatusPill status={s.status} />
                  <strong>{s.count}</strong>
                </Link>
              ))}
            </div>
          )}
        </section>
      </div>
    </div>
  )
}
