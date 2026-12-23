import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { getErrorMessage, restaurantsApi } from '../api/client'
import { useToast } from '../context/ToastContext'
import ImageUpload from '../components/ImageUpload'
import { ErrorBox, Spinner } from '../components/Status'

const empty = {
  name: '',
  description: '',
  cuisine: '',
  area: '',
  rating: 4.0,
  deliveryTimeMins: 30,
  costForTwo: 400,
  isOpen: true,
  imageUrl: '',
}

// same page for "add" and "edit"
export default function RestaurantFormPage() {
  const { id } = useParams()
  const isEdit = !!id
  const navigate = useNavigate()
  const { showToast } = useToast()

  const [form, setForm] = useState(empty)
  const [loading, setLoading] = useState(isEdit)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    if (!isEdit) return
    let ignore = false

    restaurantsApi
      .getById(id)
      .then((r) => {
        if (ignore) return
        setForm({
          name: r.name,
          description: r.description ?? '',
          cuisine: r.cuisine,
          area: r.area,
          rating: r.rating,
          deliveryTimeMins: r.deliveryTimeMins,
          costForTwo: r.costForTwo,
          isOpen: r.isOpen,
          imageUrl: r.imageUrl ?? '',
        })
      })
      .catch((err) => !ignore && setError(getErrorMessage(err)))
      .finally(() => !ignore && setLoading(false))

    return () => {
      ignore = true
    }
  }, [id, isEdit])

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target
    setForm((prev) => ({
      ...prev,
      [name]: type === 'checkbox' ? checked : type === 'number' ? Number(value) : value,
    }))
  }

  const handleSubmit = async (e) => {
    e.preventDefault()
    setSaving(true)
    setError('')
    try {
      const saved = isEdit ? await restaurantsApi.update(id, form) : await restaurantsApi.create(form)
      showToast(isEdit ? 'Restaurant updated' : 'Restaurant added. Now add some dishes!')
      navigate(isEdit ? '/admin/restaurants' : `/admin/restaurants/${saved.id}/menu`)
    } catch (err) {
      setError(getErrorMessage(err))
      setSaving(false)
    }
  }

  if (loading) return <Spinner />

  return (
    <div className="form-page">
      <Link to="/admin/restaurants" className="back-link">
        ← Restaurants
      </Link>
      <h1>{isEdit ? 'Edit restaurant' : 'Add a restaurant'}</h1>

      <form className="form-card" onSubmit={handleSubmit}>
        <ErrorBox message={error} />

        <ImageUpload label="Cover photo" value={form.imageUrl} onChange={(url) => setForm((p) => ({ ...p, imageUrl: url }))} />

        <label>
          Name
          <input name="name" value={form.name} onChange={handleChange} required maxLength={100} />
        </label>

        <label>
          Short description
          <textarea name="description" rows={2} value={form.description} onChange={handleChange} maxLength={300} />
        </label>

        <div className="form-row two">
          <label>
            Cuisine
            <input name="cuisine" value={form.cuisine} onChange={handleChange} required maxLength={100} placeholder="North Indian, Chinese" />
          </label>
          <label>
            Area
            <input name="area" value={form.area} onChange={handleChange} required maxLength={100} placeholder="Saket" />
          </label>
        </div>

        <div className="form-row three">
          <label>
            Rating (0-5)
            <input name="rating" type="number" min={0} max={5} step={0.1} value={form.rating} onChange={handleChange} />
          </label>
          <label>
            Delivery time (min)
            <input name="deliveryTimeMins" type="number" min={5} max={180} value={form.deliveryTimeMins} onChange={handleChange} />
          </label>
          <label>
            Cost for two (₹)
            <input name="costForTwo" type="number" min={0} value={form.costForTwo} onChange={handleChange} />
          </label>
        </div>

        <label className="toggle">
          <input name="isOpen" type="checkbox" checked={form.isOpen} onChange={handleChange} />
          <span className="toggle-track" />
          Open for orders
        </label>

        <button className="btn btn-block" type="submit" disabled={saving}>
          {saving ? 'Saving...' : isEdit ? 'Save changes' : 'Add restaurant'}
        </button>
      </form>
    </div>
  )
}
