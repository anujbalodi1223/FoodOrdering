import { useState } from 'react'
import { Link } from 'react-router-dom'
import { getErrorMessage, restaurantsApi } from '../api/client'
import { useToast } from '../context/ToastContext'
import useFetch from '../hooks/useFetch'
import FoodImage from '../components/FoodImage'
import { EmptyState, ErrorBox, Spinner } from '../components/Status'
import { formatPrice } from '../utils'

const fetchAll = () => restaurantsApi.getAll()

export default function AdminRestaurantsPage() {
  const { data: restaurants, loading, error, reload } = useFetch(fetchAll)
  const { showToast } = useToast()
  const [busyId, setBusyId] = useState(null)

  const toggleOpen = async (r) => {
    setBusyId(r.id)
    try {
      await restaurantsApi.setOpen(r.id, !r.isOpen)
      showToast(`${r.name} is now ${r.isOpen ? 'closed' : 'open'}`)
      await reload()
    } catch (err) {
      showToast(getErrorMessage(err), 'error')
    } finally {
      setBusyId(null)
    }
  }

  return (
    <div className="admin-page">
      <div className="dashboard-head">
        <div>
          <h1>Restaurants</h1>
          <p className="muted">Add restaurants, update their menu or close them for the day.</p>
        </div>
        <Link to="/admin/restaurants/new" className="btn">
          + Add restaurant
        </Link>
      </div>

      {loading && !restaurants && <Spinner />}
      <ErrorBox message={error} onRetry={reload} />
      {restaurants?.length === 0 && <EmptyState icon="🏪" title="No restaurants yet" />}

      <div className="admin-restaurant-list">
        {restaurants?.map((r) => (
          <div key={r.id} className={`admin-restaurant ${r.isOpen ? '' : 'closed'}`}>
            <FoodImage src={r.imageUrl} alt={r.name} hint={r.cuisine} className="admin-restaurant-img" />
            <div className="admin-restaurant-info">
              <Link to={`/restaurants/${r.id}`} className="table-title">
                {r.name}
              </Link>
              <span className="muted small">
                {r.cuisine} · {r.area}
              </span>
              <span className="small">
                ★ {r.rating.toFixed(1)} · {r.deliveryTimeMins} min · {formatPrice(r.costForTwo)} for two · {r.menuCount} dishes
              </span>
            </div>

            <label className="toggle" title={r.isOpen ? 'Taking orders' : 'Closed'}>
              <input type="checkbox" checked={r.isOpen} onChange={() => toggleOpen(r)} disabled={busyId === r.id} />
              <span className="toggle-track" />
              {r.isOpen ? 'Open' : 'Closed'}
            </label>

            <div className="button-row">
              <Link to={`/admin/restaurants/${r.id}/menu`} className="btn btn-small">
                Menu
              </Link>
              <Link to={`/admin/restaurants/${r.id}/edit`} className="btn btn-outline btn-small">
                Edit
              </Link>
            </div>
          </div>
        ))}
      </div>
    </div>
  )
}
