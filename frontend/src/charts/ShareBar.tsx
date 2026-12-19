import { inr } from '../format'

interface Part {
  name: string
  value: number
  color: string
}

// One whole split into parts, e.g. total deposits = savings + fixed deposits.
export default function ShareBar({ parts }: { parts: Part[] }) {
  const total = parts.reduce((sum, p) => sum + p.value, 0)
  const share = (p: Part) => `${((p.value / total) * 100).toFixed(1)}%`
  const visible = parts.filter((p) => p.value > 0)

  return (
    <div className="share">
      <div className="share-bar" role="img" aria-label={visible.map((p) => `${p.name} ${share(p)}`).join(', ')}>
        {visible.map((p) => (
          <span key={p.name} style={{ flexGrow: p.value, background: p.color }}>
            {p.value / total >= 0.15 && share(p)}
          </span>
        ))}
      </div>
      <ul className="legend">
        {parts.map((p) => (
          <li key={p.name}>
            <i style={{ background: p.color }} />
            {p.name} <strong>{inr.format(p.value)}</strong>
          </li>
        ))}
      </ul>
    </div>
  )
}
