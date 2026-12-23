export default function QuantityControl({ quantity, onAdd, onRemove, disabled }) {
  if (quantity === 0) {
    return (
      <button type="button" className="qty-add" onClick={onAdd} disabled={disabled}>
        ADD
      </button>
    )
  }

  return (
    <div className="qty">
      <button type="button" onClick={onRemove} aria-label="Remove one">
        −
      </button>
      <span>{quantity}</span>
      <button type="button" onClick={onAdd} aria-label="Add one">
        +
      </button>
    </div>
  )
}
