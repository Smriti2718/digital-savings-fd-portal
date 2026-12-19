import { Bar, BarChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import { axisFormatter } from '../format'
import ChartTooltip from './ChartTooltip'

export interface Column {
  label: string
  value: number
  detail: string
}

interface ColumnChartProps {
  columns: Column[]
  description: string
  color: string
}

export default function ColumnChart({ columns, description, color }: ColumnChartProps) {
  // Labels can repeat (two runs on one day), so each column's position is its key.
  const data = columns.map((c, i) => ({ ...c, position: i }))

  return (
    <div className="chart" role="group" aria-label={description}>
      <ResponsiveContainer width="100%" height={220}>
        <BarChart data={data} margin={{ top: 8, right: 8, bottom: 0, left: 0 }}>
          <CartesianGrid vertical={false} stroke="var(--grid)" />
          <XAxis
            dataKey="position"
            tickFormatter={(i: number) => columns[i]?.label ?? ''}
            tickLine={false}
            tickMargin={8}
            axisLine={{ stroke: 'var(--axis)' }}
            minTickGap={12}
          />
          <YAxis
            width={76}
            tickFormatter={axisFormatter(Math.max(...columns.map((c) => c.value)))}
            tickLine={false}
            axisLine={false}
          />
          <Tooltip content={<ChartTooltip />} cursor={{ fill: 'var(--hover)' }} />
          <Bar dataKey="value" fill={color} maxBarSize={24} radius={[4, 4, 0, 0]} isAnimationActive={false} />
        </BarChart>
      </ResponsiveContainer>
    </div>
  )
}
