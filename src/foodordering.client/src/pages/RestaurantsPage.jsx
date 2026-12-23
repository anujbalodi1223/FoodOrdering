import { useDeferredValue, useMemo } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import { restaurantsApi } from '../api/client'
import useFetch from '../hooks/useFetch'
import { useAuth } from '../context/AuthContext'
import RestaurantCard from '../components/RestaurantCard'
import { EmptyState, ErrorBox, Spinner } from '../components/Status'

const SORTS = {
  rating: (a, b) => b.rating - a.rating,
  time: (a, b) => a.deliveryTimeMins - b.deliveryTimeMins,
  costLow: (a, b) => a.costForTwo - b.costForTwo,
}

const fetchAll = () => restaurantsApi.getAll()

export default function RestaurantsPage() {
  const { data: restaurants, loading, error, reload } = useFetch(fetchAll)
  const { isAdmin, user } = useAuth()

  // filters live in the url, so refresh / back button keeps them
  const [params, setParams] = useSearchParams()
  const search = params.get('q') ?? ''
  const cuisine = params.get('cuisine') ?? ''
  const vegOnly = params.get('veg') === '1'
  const openOnly = params.get('open') === '1'
  const sortBy = SORTS[params.get('sort')] ? params.get('sort') : 'rating'

  const deferredSearch = useDeferredValue(search)

  const setParam = (key, value) => {
    setParams(
      (prev) => {
        const next = new URLSearchParams(prev)
        if (!value) next.delete(key)
        else next.set(key, value)
        return next
      },
      { replace: true },
    )
  }

  // unique cuisine words for the filter chips, e.g. "Italian, Fast Food" -> two chips
  const cuisines = useMemo(() => {
    const all = (restaurants ?? []).flatMap((r) => r.cuisine.split(',').map((c) => c.trim()))
    return [...new Set(all)].sort()
  }, [restaurants])

  const visible = useMemo(() => {
    if (!restaurants) return []
    const term = deferredSearch.trim().toLowerCase()

    return restaurants
      .filter((r) => !term || r.name.toLowerCase().includes(term) || r.cuisine.toLowerCase().includes(term))
      .filter((r) => !cuisine || r.cuisine.toLowerCase().includes(cuisine.toLowerCase()))
      .filter((r) => !vegOnly || r.hasVeg)
      .filter((r) => !openOnly || r.isOpen)
      .sort((a, b) => (a.isOpen === b.isOpen ? SORTS[sortBy](a, b) : a.isOpen ? -1 : 1))
  }, [restaurants, deferredSearch, cuisine, vegOnly, openOnly, sortBy])

  const greeting = user && !isAdmin ? `Hey ${user.name.split(' ')[0]}, what's on your mind?` : 'Hungry? We got you.'

  return (
    <>
      <section className="hero food-hero">
        <div className="hero-text">
          <h1>{greeting}</h1>
          <p>Order from the best restaurants around you. Hot food, delivered fast.</p>
        </div>

        <div className="toolbar">
          <input
            className="search-input"
            placeholder="Search for restaurants or cuisines..."
            value={search}
            onChange={(e) => setParam('q', e.target.value)}
          />
          <select value={sortBy} onChange={(e) => setParam('sort', e.target.value === 'rating' ? '' : e.target.value)}>
            <option value="rating">Sort: Rating</option>
            <option value="time">Fastest delivery</option>
            <option value="costLow">Cost: Low to high</option>
          </select>
        </div>
      </section>

      <div className="filter-bar">
        <button type="button" className={`chip ${!cuisine ? 'active' : ''}`} onClick={() => setParam('cuisine', '')}>
          All
        </button>
        {cuisines.map((c) => (
          <button
            key={c}
            type="button"
            className={`chip ${cuisine === c ? 'active' : ''}`}
            onClick={() => setParam('cuisine', cuisine === c ? '' : c)}
          >
            {c}
          </button>
        ))}
        <span className="filter-divider" />
        <button type="button" className={`chip ${vegOnly ? 'active veg' : ''}`} onClick={() => setParam('veg', vegOnly ? '' : '1')}>
          🟢 Pure veg options
        </button>
        <button type="button" className={`chip ${openOnly ? 'active' : ''}`} onClick={() => setParam('open', openOnly ? '' : '1')}>
          Open now
        </button>
      </div>

      {loading && <Spinner text="Finding restaurants..." />}
      <ErrorBox message={error} onRetry={reload} />

      {!loading && !error && visible.length === 0 && (
        <EmptyState icon="🔍" title={restaurants?.length ? 'No restaurants match your filters' : 'No restaurants yet'}>
          {isAdmin && !restaurants?.length && (
            <Link to="/admin/restaurants/new" className="btn">
              Add the first restaurant
            </Link>
          )}
        </EmptyState>
      )}

      {visible.length > 0 && (
        <>
          <h2 className="section-title">
            {visible.length} restaurant{visible.length === 1 ? '' : 's'} to explore
          </h2>
          <div className={`restaurant-grid ${search !== deferredSearch ? 'is-stale' : ''}`}>
            {visible.map((r) => (
              <RestaurantCard key={r.id} restaurant={r} />
            ))}
          </div>
        </>
      )}
    </>
  )
}
