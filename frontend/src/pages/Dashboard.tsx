import { useEffect, useState } from 'react'
import { api } from '../api'
import type { AccountSummary } from '../api'

const inr = new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR' })

export default function Dashboard() {
  const [account, setAccount] = useState<AccountSummary | null>(null)
  const [amount, setAmount] = useState('')
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  const [busy, setBusy] = useState(false)

  useEffect(() => {
    api
      .getAccount()
      .then(setAccount)
      .catch((err: Error) => setError(err.message))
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
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Something went wrong')
    } finally {
      setBusy(false)
    }
  }

  if (!account) {
    return error ? <p className="error">{error}</p> : <p>Loading…</p>
  }

  return (
    <div className="dashboard">
      <section className="card">
        <p className="muted">
          Savings account {account.accountNumber} · {account.annualInterestRate}% p.a.
        </p>
        <p className="balance">{inr.format(account.balance)}</p>
        <p className="muted">
          Interest earned, not yet credited: {inr.format(account.accruedInterest)} (credited monthly)
        </p>
      </section>

      <section className="card">
        <h2>Deposit or withdraw</h2>
        <form className="row" onSubmit={(e) => e.preventDefault()}>
          <input
            type="number"
            min="0.01"
            step="0.01"
            placeholder="Amount in ₹"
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

      <section className="card">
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