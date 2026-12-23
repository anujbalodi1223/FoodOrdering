export default function VegMark({ isVeg }) {
  return <span className={`veg-mark ${isVeg ? 'veg' : 'non-veg'}`} title={isVeg ? 'Veg' : 'Non-veg'} />
}
