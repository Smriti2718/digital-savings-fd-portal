import { useEffect, useState } from 'react'
import { api } from '../api'
import type { ActiveFdRow, BankClock, CustomerRow, DepositReport, InterestRun } from '../api'

const inr = new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR' })
const formatDate = (date: string) =>
  new Date(`${date}T00:00:00`).toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric' })

interface AdminData {
  clock: BankClock
  report: DepositReport
  customers: CustomerRow[]
  fds: ActiveFdRow[]
  runs: InterestRun[]
}

async function loadData(): Promise<AdminData> {
  const [clock, report, customers, fds, runs] = await Promise.all([
    api.getClock(),
    api.adminDepositReport(),
    api.adminCustomers(),
    api.adminActiveFds(),
    api.interestRuns(),
  ])
  return { clock, report, customers, fds, runs }
}

export default function AdminPanel() {
  const [data, setData] = useState<AdminData | null>(null)
  const [days, setDays] = useState('30')
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  const [busy, setBusy] = useState(false)

  useEffect(() => {
    loadData()
      .then(setData)
      .catch((err: Error) => setError(err.message))
  }, [])

  // Shared by both buttons: clear old messages, block double clicks, show any error.
  async function perform(action: () => Promise<void>) {
    setError('')
    setMessage('')
    setBusy(true)
    try {
      await action()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Something went wrong')
    } finally {
      setBusy(false)
    }
  }

  function handleRun() {
    return perform(async () => {
      const run = await api.runInterest()
      setMessage(
        `Interest run for ${formatDate(run.asOfDate)} done: accrued ${inr.format(run.interestAccrued)}, ` +
          `credited ${inr.format(run.interestCredited)}, ${run.fdsMatured} FD(s) matured.`,
      )
      setData(await loadData())
    })
  }

  function handleAdvance() {
    return perform(async () => {
      const updated = await api.advanceClock(Number(days))
      setMessage(`Bank date is now ${formatDate(updated.bankDate)}. Run interest to process up to this date.`)
      setData(await loadData())
    })
  }

  if (!data) {
    return error ? <p className="error">{error}</p> : <p>Loading…</p>
  }

  const { clock, report, customers, fds, runs } = data
  const dayCount = Number(days)
  const validDays = Number.isInteger(dayCount) && dayCount >= 1 && dayCount <= 1000

  return (
    <div className="dashboard">
      {message && <p className="success">{message}</p>}
      {error && <p className="error">{error}</p>}

      <section className="totals">
        <div className="card">
          <p className="muted">Total deposits</p>
          <p className="balance">{inr.format(report.totalDeposits)}</p>
          <p className="muted">{report.customerCount} customer(s)</p>
        </div>
        <div className="card">
          <p className="muted">Savings balance</p>
          <p className="balance">{inr.format(report.totalSavingsBalance)}</p>
          <p className="muted">Interest not yet credited: {inr.format(report.totalAccruedInterest)}</p>
        </div>
        <div className="card">
          <p className="muted">Active FDs ({report.activeFdCount})</p>
          <p className="balance">{inr.format(report.totalActiveFdPrincipal)}</p>
          <p className="muted">Value at maturity: {inr.format(report.totalActiveFdMaturityValue)}</p>
        </div>
      </section>

      <section className="card">
        <h2>Interest job</h2>
        <p className="muted">
          Accrues savings interest, credits it once a month and pays out matured FDs. It also runs automatically, and
          running it twice on the same day never pays twice.
        </p>
        <p>
          <button disabled={busy} onClick={() => void handleRun()}>
            Run interest now
          </button>
        </p>
        <h3>Bank date: {formatDate(clock.bankDate)}</h3>
        <p className="muted">
          {clock.offsetDays === 0 ? 'Same as the real date.' : `${clock.offsetDays} day(s) ahead of the real date.`}{' '}
          Demo only: the date can only move forward. Restarting the API resets it, but interest already paid stays paid.
        </p>
        <form
          className="row"
          onSubmit={(e) => {
            e.preventDefault()
            void handleAdvance()
          }}
        >
          <input
            type="number"
            min="1"
            max="1000"
            step="1"
            aria-label="Days to move forward"
            value={days}
            onChange={(e) => setDays(e.target.value)}
          />
          <button type="submit" className="secondary" disabled={busy || !validDays}>
            Move date forward (days)
          </button>
        </form>
      </section>

      <section className="card scroll">
        <h2>Customers</h2>
        {customers.length === 0 ? (
          <p className="muted">No customers yet.</p>
        ) : (
          <table>
            <thead>
              <tr>
                <th>Customer</th>
                <th>Account</th>
                <th className="num">Balance</th>
                <th className="num">Interest not credited</th>
                <th className="num">Active FDs</th>
                <th className="num">FD principal</th>
                <th className="num">Total deposits</th>
              </tr>
            </thead>
            <tbody>
              {customers.map((c) => (
                <tr key={c.id}>
                  <td>
                    {c.fullName}
                    <br />
                    <span className="muted">{c.email}</span>
                  </td>
                  <td>
                    {c.accountNumber}
                    <br />
                    <span className="muted">{c.annualInterestRate}% p.a.</span>
                  </td>
                  <td className="num">{inr.format(c.balance)}</td>
                  <td className="num">{inr.format(c.accruedInterest)}</td>
                  <td className="num">{c.activeFdCount}</td>
                  <td className="num">{inr.format(c.activeFdPrincipal)}</td>
                  <td className="num">{inr.format(c.totalDeposits)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </section>

      <section className="card scroll">
        <h2>Active fixed deposits</h2>
        {fds.length === 0 ? (
          <p className="muted">No active FDs.</p>
        ) : (
          <table>
            <thead>
              <tr>
                <th>FD number</th>
                <th>Customer</th>
                <th className="num">Principal</th>
                <th className="num">Rate</th>
                <th className="num">Tenure</th>
                <th>Matures on</th>
                <th className="num">Days left</th>
                <th className="num">Maturity amount</th>
              </tr>
            </thead>
            <tbody>
              {fds.map((fd) => (
                <tr key={fd.id}>
                  <td>{fd.fdNumber}</td>
                  <td>{fd.customerName}</td>
                  <td className="num">{inr.format(fd.principal)}</td>
                  <td className="num">{fd.annualInterestRate}%</td>
                  <td className="num">{fd.tenureMonths} months</td>
                  <td>{formatDate(fd.maturityDate)}</td>
                  <td className="num">{fd.daysToMaturity <= 0 ? 'Due' : fd.daysToMaturity}</td>
                  <td className="num">{inr.format(fd.maturityAmount)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </section>

      <section className="card scroll">
        <h2>Recent interest runs</h2>
        {runs.length === 0 ? (
          <p className="muted">No interest runs yet.</p>
        ) : (
          <table>
            <thead>
              <tr>
                <th>Bank date</th>
                <th>Triggered by</th>
                <th className="num">Accrued</th>
                <th className="num">Credited</th>
                <th className="num">FDs matured</th>
                <th className="num">FD payout</th>
              </tr>
            </thead>
            <tbody>
              {runs.map((run) => (
                <tr key={run.id}>
                  <td>{formatDate(run.asOfDate)}</td>
                  <td>{run.triggeredBy}</td>
                  <td className="num">{inr.format(run.interestAccrued)}</td>
                  <td className="num">{inr.format(run.interestCredited)}</td>
                  <td className="num">{run.fdsMatured}</td>
                  <td className="num">{inr.format(run.fdPayout)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </section>
    </div>
  )
}
