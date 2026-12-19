import { inr } from '../format'

interface TooltipRow {
  name?: unknown
  value?: unknown
  color?: string
  payload?: { detail?: string }
}

interface ChartTooltipProps {
  active?: boolean
  payload?: readonly TooltipRow[]
  label?: unknown
  showNames?: boolean // for charts with more than one series
}

// Recharts fills in active, payload and label when the pointer or keyboard reaches a point.
export default function ChartTooltip({ active, payload, label, showNames = false }: ChartTooltipProps) {
  if (!active || !payload?.length) return null

  return (
    <div className="tooltip">
      {showNames && <span>{String(label)}</span>}
      {payload.map((row) => (
        <div key={String(row.name)}>
          <strong>{inr.format(Number(row.value))}</strong>
          {showNames ? (
            <span>
              <i style={{ background: row.color }} /> {String(row.name)}
            </span>
          ) : (
            <span>{row.payload?.detail}</span>
          )}
        </div>
      ))}
    </div>
  )
}
