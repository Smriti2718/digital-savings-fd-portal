import { Bar, BarChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts'
import type { CustomerRow } from '../api'
import { axisFormatter } from '../format'
import ChartTooltip from './ChartTooltip'

// One horizontal bar per customer: savings (blue) + active FD principal (orange).
export default function CustomerDepositsChart({ customers }: { customers: CustomerRow[] }) {
  return (
    <div className="chart" role="group" aria-label="Bar chart of savings and fixed deposits for each customer">
      <ResponsiveContainer width="100%" height={48 + customers.length * 44}>
        <BarChart data={customers} layout="vertical" margin={{ top: 0, right: 24, bottom: 0, left: 0 }}>
          <CartesianGrid horizontal={false} stroke="var(--grid)" />
          <XAxis
            type="number"
            tickFormatter={axisFormatter(Math.max(...customers.map((c) => c.totalDeposits)))}
            tickLine={false}
            tickMargin={8}
            axisLine={false}
            minTickGap={16}
          />
          <YAxis type="category" dataKey="fullName" width={110} tickLine={false} axisLine={{ stroke: 'var(--axis)' }} />
          <Tooltip content={<ChartTooltip showNames />} cursor={{ fill: 'var(--hover)' }} />
          {/* The white outline leaves a small gap between the two parts. */}
          <Bar
            dataKey="balance"
            name="Savings"
            stackId="deposits"
            fill="var(--chart-savings)"
            stroke="var(--surface)"
            strokeWidth={2}
            maxBarSize={24}
            isAnimationActive={false}
          />
          <Bar
            dataKey="activeFdPrincipal"
            name="Fixed deposits"
            stackId="deposits"
            fill="var(--chart-fd)"
            stroke="var(--surface)"
            strokeWidth={2}
            maxBarSize={24}
            radius={[0, 4, 4, 0]}
            isAnimationActive={false}
          />
        </BarChart>
      </ResponsiveContainer>
      <ul className="legend">
        <li>
          <i style={{ background: 'var(--chart-savings)' }} />
          Savings
        </li>
        <li>
          <i style={{ background: 'var(--chart-fd)' }} />
          Fixed deposits
        </li>
      </ul>
    </div>
  )
}
