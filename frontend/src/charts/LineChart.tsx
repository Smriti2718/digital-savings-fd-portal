import { Area, AreaChart, CartesianGrid, ReferenceDot, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import { axisFormatter, inr } from '../format'
import ChartTooltip from './ChartTooltip'

export interface LinePoint {
  x: number
  value: number
  detail: string
}

interface LineChartProps {
  points: LinePoint[]
  description: string
  color: string
  formatX: (x: number) => string
  ticks?: number[]
  step?: boolean // the value stays flat and then jumps, like an account balance
  fromZero?: boolean // start the y-axis at 0 and shade the area under the line
  labelEnd?: boolean // write the last value on the chart
}

export default function LineChart({ points, description, color, formatX, ticks, step, fromZero, labelEnd }: LineChartProps) {
  const last = points[points.length - 1]
  const format = axisFormatter(Math.max(...points.map((p) => p.value)))

  return (
    <div className="chart" role="group" aria-label={description}>
      <ResponsiveContainer width="100%" height={240}>
        <AreaChart data={points} margin={{ top: 28, right: 24, bottom: 0, left: 0 }}>
          <CartesianGrid vertical={false} stroke="var(--grid)" />
          <XAxis
            dataKey="x"
            type="number"
            domain={['dataMin', 'dataMax']}
            ticks={ticks}
            tickFormatter={formatX}
            tickLine={false}
            tickMargin={8}
            axisLine={{ stroke: 'var(--axis)' }}
            minTickGap={24}
          />
          <YAxis
            width={76}
            domain={fromZero ? [0, 'auto'] : ['auto', 'auto']}
            tickFormatter={format}
            tickLine={false}
            axisLine={false}
          />
          <Tooltip content={<ChartTooltip />} cursor={{ stroke: 'var(--axis)' }} />
          <Area
            dataKey="value"
            type={step ? 'stepAfter' : 'linear'}
            stroke={color}
            strokeWidth={2}
            fill={color}
            fillOpacity={fromZero ? 0.1 : 0}
            activeDot={{ r: 5, stroke: 'var(--surface)', strokeWidth: 2 }}
            isAnimationActive={false}
          />
          {labelEnd && (
            <ReferenceDot
              x={last.x}
              y={last.value}
              r={5}
              fill={color}
              stroke="var(--surface)"
              strokeWidth={2}
              label={({ viewBox }) => {
                const box = viewBox as { x: number; y: number }
                return (
                  <text className="value" x={box.x + 10} y={box.y - 8} textAnchor="end">
                    {inr.format(last.value)}
                  </text>
                )
              }}
            />
          )}
        </AreaChart>
      </ResponsiveContainer>
    </div>
  )
}
