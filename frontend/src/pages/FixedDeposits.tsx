import { useEffect, useState } from 'react'
import { api } from '../api'
import type { ClosureQuote, FdProduct, FdQuote, FixedDeposit } from '../api'

const inr = new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR' })

function formatDate(value: string) {
  return new Date(value).toLocaleDateString('en-IN', { day: 'numeric', month: 'short', year: 'numeric' })
}

export default function FixedDeposits() {
  const [product, setProduct] = useState<FdProduct | null>(null)
  const [fds, setFds] = useState<FixedDeposit[]>([])
  const [amount, setAmount] = useState('')
  const [tenure, setTenure] = useState('12')
  const [quote, setQuote] = useState<FdQuote | null>(null)
  const [closing, setClosing] = useState<{ fd: FixedDeposit; quote: ClosureQuote } | null>(null)
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  const [busy, setBusy] = useState(false)

  useEffect(() => {
    Promise.all([api.getFdProduct(), api.listFds()])
      .then(([p, list]) => {
        setProduct(p)
        setFds(list)
      })
      .catch((err: Error) => setError(err.message))
  }, [])

  // One helper for every button: clear messages, mark busy, show any error.
  async function run(action: () => Promise<void>) {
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

  const getQuote = () =>
    run(async () => {
      setQuote(await api.quoteFd(Number(amount), Number(tenure)))
    })

  const openFd = () =>
    run(async () => {
      const fd = await api.openFd(Number(amount), Number(tenure))
      setMessage(`FD ${fd.fdNumber} opened. It matures on ${formatDate(fd.maturityDate)} for ${inr.format(fd.maturityAmount)}.`)
      setQuote(null)
      setAmount('')
      setFds(await api.listFds())
    })

  const startClosing = (fd: FixedDeposit) =>
    run(async () => {
      setClosing({ fd, quote: await api.closureQuote(fd.id) })
    })

  const confirmClose = () =>
    run(async () => {
      if (!closing) return
      const fd = await api.closeFd(closing.fd.id)
      setMessage(`FD ${fd.fdNumber} closed. ${inr.format(fd.payoutAmount ?? 0)} was credited to your savings account.`)
      setClosing(null)
      setFds(await api.listFds())
    })

  return (
    <div className="dashboard">
      <section className="card">
        <h2>Open a fixed deposit</h2>
        {product && (
          <p className="muted">
            Bank rates: {product.rateSlabs.map((s) => `${s.minMonths}–${s.maxMonths} months ${s.rate}%`).join(' · ')}
          </p>
        )}
        <form className="row" onSubmit={(e) => e.preventDefault()}>
          <input
            type="number"
            min={product?.minAmount}
            step="1"
            placeholder="Amount in ₹"
            value={amount}
            onChange={(e) => {
              setAmount(e.target.value)
              setQuote(null)
            }}
          />
          <input
            type="number"
            min="1"
            placeholder="Tenure in months"
            value={tenure}
            onChange={(e) => {
              setTenure(e.target.value)
              setQuote(null)
            }}
          />
          <button type="button" disabled={busy || !amount || !tenure} onClick={() => void getQuote()}>
            Get quote
          </button>
        </form>

        {quote && (
          <div className="quote">
            <p>
              Rate <strong>{quote.annualInterestRate}% p.a.</strong> (compounded quarterly) · Matures on{' '}
              <strong>{formatDate(quote.maturityDate)}</strong>
            </p>
            <p>
              You deposit {inr.format(quote.principal)} and receive <strong>{inr.format(quote.maturityAmount)}</strong>{' '}
              (interest {inr.format(quote.interestEarned)})
            </p>
            <button type="button" disabled={busy} onClick={() => void openFd()}>
              Confirm and open FD
            </button>
          </div>
        )}

        {message && <p className="success">{message}</p>}
        {error && <p className="error">{error}</p>}
      </section>

      {closing && (
        <section className="card warning">
          <h2>Break FD {closing.fd.fdNumber}?</h2>
          <p>
            Held for {closing.quote.daysHeld} days, so interest is paid at {closing.quote.applicableRate}% instead of{' '}
            {closing.fd.annualInterestRate}%.
          </p>
          <p>
            You will receive <strong>{inr.format(closing.quote.payoutAmount)}</strong> (penalty{' '}
            {inr.format(closing.quote.penaltyAmount)}).
          </p>
          <div className="row">
            <button type="button" className="danger" disabled={busy} onClick={() => void confirmClose()}>
              Yes, break this FD
            </button>
            <button type="button" className="secondary" disabled={busy} onClick={() => setClosing(null)}>
              Cancel
            </button>
          </div>
        </section>
      )}

      <section className="card">
        <h2>My fixed deposits</h2>
        {fds.length === 0 ? (
          <p className="muted">No fixed deposits yet.</p>
        ) : (
          <table>
            <thead>
              <tr>
                <th>FD number</th>
                <th className="num">Principal</th>
                <th>Rate</th>
                <th>Tenure</th>
                <th>Matures on</th>
                <th className="num">Maturity / payout</th>
                <th>Status</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {fds.map((fd) => (
                <tr key={fd.id}>
                  <td>{fd.fdNumber}</td>
                  <td className="num">{inr.format(fd.principal)}</td>
                  <td>{fd.annualInterestRate}%</td>
                  <td>{fd.tenureMonths} months</td>
                  <td>{formatDate(fd.maturityDate)}</td>
                  <td className="num">
                    {fd.status === 'Active' ? inr.format(fd.maturityAmount) : `Paid ${inr.format(fd.payoutAmount ?? 0)}`}
                  </td>
                  <td>{fd.status}</td>
                  <td>
                    {fd.status === 'Active' && (
                      <button type="button" className="small secondary" disabled={busy} onClick={() => void startClosing(fd)}>
                        Break
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </section>
    </div>
  )
}