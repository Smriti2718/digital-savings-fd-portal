import { useEffect, useState } from 'react'
import { api } from '../api'
import type { AccountSummary, BalancePoint, FixedDeposit } from '../api'
import LineChart from '../charts/LineChart'
import ShareBar from '../charts/ShareBar'
import { formatDate, inr } from '../format'

const toTime = (date: string) => new Date(`${date}T00:00:00`).getTime()

export default function Dashboard() {
  const [account, setAccount] = useState<AccountSummary | null>(null)
  const [fds, setFds] = useState<FixedDeposit[]>([])
  const [history, setHistory] = useState<BalancePoint[] | null>(null)
  const [amount, setAmount] = useState('')
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  const [busy, setBusy] = useState(false)

  useEffect(() => {
    Promise.all([api.getAccount(), api.listFds()])
      .then(([summary, deposits]) => {
        setAccount(summary)
        setFds(deposits)
      })
      .catch((err: Error) => setError(err.message))

    // Loaded separately: if only the graph fails, the rest of the page still works.
    api.balanceHistory().then(setHistory, () => setHistory(null))
  }, [])

  async function handleTransaction(kind: 'deposit' | 'withdraw') {
    setError('')
    setMessage('')
    setBusy(true)
    try {
      const value = Number(amount)
      const txn = kind === 'deposit' ? await api.deposit(value) : await api.withdraw(value)
      setMessage(`${txn.type} of ${inr.format(txn.amount)} done. New balance: ${inr.format(txn.balanceAfter)}`)
      setAmount('')
      setAccount(await api.getAccount())
      setHistory(await api.balanceHistory().catch(() => null))
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Something went wrong')
    } finally {
      setBusy(false)
    }
  }

  if (!account) {
    return error ? <p className="error">{error}</p> : <p>Loading…</p>
  }

  const fdTotal = fds.filter((fd) => fd.status === 'Active').reduce((sum, fd) => sum + fd.principal, 0)
  const trend = (history ?? []).map((p) => ({
    x: toTime(p.date),
    value: p.balance,
    detail: `End of ${formatDate(p.date)}`,
  }))

  return (
    <div className="dashboard">
      <section className="card hero">
        <p className="muted">Savings account {account.accountNumber}</p>
        <p className="balance">{inr.format(account.balance)}</p>
        <div className="facts">
          <div>
            <span className="muted">Interest rate</span>
            <strong>{account.annualInterestRate}% p.a.</strong>
          </div>
          <div>
            <span className="muted">Interest earned, not yet credited</span>
            <strong>{inr.format(account.accruedInterest)}</strong>
          </div>
          <div>
            <span className="muted">Interest is credited</span>
            <strong>Monthly</strong>
          </div>
        </div>
      </section>

      <div className="split">
        <section className="card">
          <h2>Balance over time</h2>
          <p className="muted">Savings balance at the end of each day with a transaction</p>
          {trend.length < 2 ? (
            <p className="muted">
              {history ? 'The graph appears once you have transactions on two different days.' : 'Balance history is not available right now.'}
            </p>
          ) : (
            <LineChart
              points={trend}
              color="var(--chart-savings)"
              formatX={(x) => new Date(x).toLocaleDateString('en-IN', { day: 'numeric', month: 'short' })}
              step
              fromZero
              description={`Line chart of your savings balance over time. Balance now ${inr.format(account.balance)}.`}
            />
          )}
        </section>

        <section className="card">
          <h2>Where your money is</h2>
          <p className="muted">Savings balance and active fixed deposits</p>
          <p className="balance">{inr.format(account.balance + fdTotal)}</p>
          {account.balance + fdTotal > 0 && (
            <ShareBar
              parts={[
                { name: 'Savings', value: account.balance, color: 'var(--chart-savings)' },
                { name: 'Fixed deposits', value: fdTotal, color: 'var(--chart-fd)' },
              ]}
            />
          )}
        </section>
      </div>

      <section className="card">
        <h2>Deposit or withdraw</h2>
        <form className="row" onSubmit={(e) => e.preventDefault()}>
          <input
            type="number"
            min="0.01"
            step="0.01"
            placeholder="Amount in ₹"
            aria-label="Amount in rupees"
            value={amount}
            onChange={(e) => setAmount(e.target.value)}
          />
          <button type="button" disabled={busy || !amount} onClick={() => void handleTransaction('deposit')}>
            Deposit
          </button>
          <button
            type="button"
            className="secondary"
            disabled={busy || !amount}
            onClick={() => void handleTransaction('withdraw')}
          >
            Withdraw
          </button>
        </form>
        {message && <p className="success">{message}</p>}
        {error && <p className="error">{error}</p>}
      </section>

      <section className="card scroll">
        <h2>Recent transactions</h2>
        {account.recentTransactions.length === 0 ? (
          <p className="muted">No transactions yet.</p>
        ) : (
          <table>
            <thead>
              <tr>
                <th>Date</th>
                <th>Description</th>
                <th className="num">Amount</th>
                <th className="num">Balance</th>
              </tr>
            </thead>
            <tbody>
              {account.recentTransactions.map((t) => {
                const isCredit = t.isCredit
                return (
                  <tr key={t.id}>
                    <td>{new Date(t.createdAt).toLocaleString('en-IN')}</td>
                    <td>{t.description}</td>
                    <td className={`num ${isCredit ? 'credit' : 'debit'}`}>
                      {isCredit ? '+' : '−'}
                      {inr.format(t.amount)}
                    </td>
                    <td className="num">{inr.format(t.balanceAfter)}</td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        )}
      </section>
    </div>
  )
}