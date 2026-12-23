import { useEffect, useState } from 'react'

const SHOW_MS = 3200
const FADE_MS = 500
const FOODS = ['🍕', '🍔', '🍛', '🥞', '🍜', '🥗', '🍩', '🌮', '🍣', '🥘', '🍟', '🧁']

export default function IntroScreen({ onDone }) {
  const [leaving, setLeaving] = useState(false)

  useEffect(() => {
    if (!leaving) {
      const timer = setTimeout(() => setLeaving(true), SHOW_MS)
      return () => clearTimeout(timer)
    }
    const timer = setTimeout(onDone, FADE_MS)
    return () => clearTimeout(timer)
  }, [leaving, onDone])

  return (
    <div
      className={`intro${leaving ? ' intro-leaving' : ''}`}
      onClick={() => setLeaving(true)}
      role="presentation"
      aria-label="FoodOrdering"
    >
      <div className="intro-plate" aria-hidden="true">
        {FOODS.map((food, i) => (
          <span
            key={food}
            className="intro-food"
            style={{
              '--angle': `${(360 / FOODS.length) * i}deg`,
              animationDelay: `${150 + i * 70}ms`,
            }}
          >
            {food}
          </span>
        ))}
        <div className="intro-dish">🍽</div>
      </div>

      <h1 className="intro-title">
        {'foodordering'.split('').map((letter, i) => (
          <span key={i} style={{ animationDelay: `${900 + i * 45}ms` }}>
            {letter}
          </span>
        ))}
      </h1>
      <p className="intro-tagline">Hungry? Your favourite food, delivered hot.</p>
    </div>
  )
}
