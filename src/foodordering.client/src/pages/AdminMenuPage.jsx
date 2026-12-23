import { useCallback, useMemo, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { getErrorMessage, restaurantsApi } from '../api/client'
import { useToast } from '../context/ToastContext'
import useFetch from '../hooks/useFetch'
import FoodImage from '../components/FoodImage'
import ImageUpload from '../components/ImageUpload'
import VegMark from '../components/VegMark'
import ConfirmDialog from '../components/ConfirmDialog'
import { EmptyState, ErrorBox, Spinner } from '../components/Status'
import { formatPrice } from '../utils'

const emptyItem = {
  name: '',
  description: '',
  category: '',
  price: 199,
  isVeg: true,
  isBestseller: false,
  isAvailable: true,
  imageUrl: '',
}

function MenuItemForm({ initial, categories, saving, onSave, onCancel }) {
  const [form, setForm] = useState(initial)

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target
    setForm((prev) => ({
      ...prev,
      [name]: type === 'checkbox' ? checked : type === 'number' ? Number(value) : value,
    }))
  }

  return (
    <form
      className="menu-form"
      onSubmit={(e) => {
        e.preventDefault()
        onSave(form)
      }}
    >
      <div className="menu-form-grid">
        <ImageUpload small label="Photo" value={form.imageUrl} onChange={(url) => setForm((p) => ({ ...p, imageUrl: url }))} />

        <div>
          <div className="form-row two">
            <label>
              Dish name
              <input name="name" value={form.name} onChange={handleChange} required maxLength={100} />
            </label>
            <label>
              Category
              <input name="category" list="menu-categories" value={form.category} onChange={handleChange} required maxLength={50} />
              <datalist id="menu-categories">
                {categories.map((c) => (
                  <option key={c} value={c} />
                ))}
              </datalist>
            </label>
          </div>

          <label>
            Description
            <input name="description" value={form.description} onChange={handleChange} maxLength={300} />
          </label>

          <div className="form-row two">
            <label>
              Price (₹)
              <input name="price" type="number" min={1} value={form.price} onChange={handleChange} required />
            </label>
            <div className="checkbox-group">
              <label className="check">
                <input name="isVeg" type="checkbox" checked={form.isVeg} onChange={handleChange} /> Veg
              </label>
              <label className="check">
                <input name="isBestseller" type="checkbox" checked={form.isBestseller} onChange={handleChange} /> Bestseller
              </label>
              <label className="check">
                <input name="isAvailable" type="checkbox" checked={form.isAvailable} onChange={handleChange} /> Available
              </label>
            </div>
          </div>
        </div>
      </div>

      <div className="button-row end">
        <button type="button" className="btn btn-outline btn-small" onClick={onCancel} disabled={saving}>
          Cancel
        </button>
        <button type="submit" className="btn btn-small" disabled={saving}>
          {saving ? 'Saving...' : 'Save dish'}
        </button>
      </div>
    </form>
  )
}

export default function AdminMenuPage() {
  const { id } = useParams()
  const { showToast } = useToast()

  const fetcher = useCallback(() => restaurantsApi.getById(id), [id])
  const { data: restaurant, loading, error, reload } = useFetch(fetcher)

  // null = closed, 'new' = add form, number = editing that item
  const [editing, setEditing] = useState(null)
  const [saving, setSaving] = useState(false)
  const [toDelete, setToDelete] = useState(null)

  const categories = useMemo(() => [...new Set((restaurant?.menu ?? []).map((m) => m.category))], [restaurant])

  const save = async (form) => {
    setSaving(true)
    try {
      if (editing === 'new') await restaurantsApi.addMenuItem(id, form)
      else await restaurantsApi.updateMenuItem(id, editing, form)
      showToast(editing === 'new' ? `${form.name} added` : `${form.name} saved`)
      setEditing(null)
      await reload()
    } catch (err) {
      showToast(getErrorMessage(err), 'error')
    } finally {
      setSaving(false)
    }
  }

  const remove = async () => {
    setSaving(true)
    try {
      await restaurantsApi.deleteMenuItem(id, toDelete.id)
      showToast(`${toDelete.name} removed`)
      setToDelete(null)
      await reload()
    } catch (err) {
      showToast(getErrorMessage(err), 'error')
    } finally {
      setSaving(false)
    }
  }

  // quick sold out / back in stock without opening the form
  const toggleAvailable = async (item) => {
    try {
      await restaurantsApi.updateMenuItem(id, item.id, { ...item, isAvailable: !item.isAvailable })
      await reload()
    } catch (err) {
      showToast(getErrorMessage(err), 'error')
    }
  }

  if (loading && !restaurant) return <Spinner />
  if (error) return <ErrorBox message={error} onRetry={reload} />

  return (
    <div className="admin-page">
      <Link to="/admin/restaurants" className="back-link">
        ← Restaurants
      </Link>

      <div className="dashboard-head">
        <div>
          <h1>{restaurant.name} menu</h1>
          <p className="muted">{restaurant.menu.length} dishes</p>
        </div>
        {editing === null && (
          <button type="button" className="btn" onClick={() => setEditing('new')}>
            + Add dish
          </button>
        )}
      </div>

      {editing === 'new' && (
        <section className="panel">
          <h3>New dish</h3>
          <MenuItemForm
            initial={{ ...emptyItem, category: categories[0] ?? '' }}
            categories={categories}
            saving={saving}
            onSave={save}
            onCancel={() => setEditing(null)}
          />
        </section>
      )}

      {restaurant.menu.length === 0 && editing === null && <EmptyState icon="🥘" title="No dishes yet" />}

      <div className="admin-menu-list">
        {restaurant.menu.map((item) =>
          editing === item.id ? (
            <section key={item.id} className="panel">
              <h3>Edit {item.name}</h3>
              <MenuItemForm
                initial={{ ...item, description: item.description ?? '', imageUrl: item.imageUrl ?? '' }}
                categories={categories}
                saving={saving}
                onSave={save}
                onCancel={() => setEditing(null)}
              />
            </section>
          ) : (
            <div key={item.id} className={`admin-menu-item ${item.isAvailable ? '' : 'unavailable'}`}>
              <FoodImage src={item.imageUrl} alt={item.name} hint={item.category + ' ' + item.name} className="admin-menu-thumb" />
              <div className="admin-menu-info">
                <span>
                  <VegMark isVeg={item.isVeg} /> <strong>{item.name}</strong>
                  {item.isBestseller && <span className="bestseller">★ Bestseller</span>}
                </span>
                <span className="muted small">
                  {item.category} · {formatPrice(item.price)}
                </span>
              </div>
              <label className="toggle small">
                <input type="checkbox" checked={item.isAvailable} onChange={() => toggleAvailable(item)} />
                <span className="toggle-track" />
                {item.isAvailable ? 'In stock' : 'Sold out'}
              </label>
              <div className="button-row">
                <button type="button" className="btn btn-outline btn-small" onClick={() => setEditing(item.id)} disabled={editing !== null}>
                  Edit
                </button>
                <button type="button" className="btn btn-danger-outline btn-small" onClick={() => setToDelete(item)} disabled={editing !== null}>
                  Delete
                </button>
              </div>
            </div>
          ),
        )}
      </div>

      <ConfirmDialog
        open={!!toDelete}
        title={`Delete ${toDelete?.name}?`}
        confirmLabel="Delete dish"
        busy={saving}
        busyLabel="Deleting..."
        onConfirm={remove}
        onClose={() => setToDelete(null)}
      >
        It will be removed from the menu. Old orders keep their copy, so nothing breaks.
      </ConfirmDialog>
    </div>
  )
}
