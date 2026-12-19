export const inr = new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR' })

const plain = new Intl.NumberFormat('en-IN', { maximumFractionDigits: 2 })

// Accepts a date ("2027-01-10") or a full timestamp. A date alone is read as local time, so the day never shifts.
export function formatDate(value: string) {
  const date = new Date(value.includes('T') ? value : `${value}T00:00:00`)
  return date.toLocaleDateString('en-IN', { day: 'numeric', month: 'short', year: 'numeric' })
}

// One unit for a whole axis: crore, lakh or plain rupees, depending on the largest value.
export function axisFormatter(max: number) {
  if (max >= 1e7) return (value: number) => (value === 0 ? '₹0' : `₹${plain.format(value / 1e7)} Cr`)
  if (max >= 1e5) return (value: number) => (value === 0 ? '₹0' : `₹${plain.format(value / 1e5)} L`)
  return (value: number) => `₹${plain.format(value)}`
}
