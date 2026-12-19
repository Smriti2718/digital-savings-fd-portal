import { useState } from 'react'
import { api } from '../api'
import type { LoginResponse } from '../api'

interface LoginProps {
  onLogin: (session: LoginResponse) => void
}

export default function Login({ onLogin }: LoginProps) {
  const [email, setEmail] = useState('asha@example.com')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)

  async function handleLogin() {
    setError('')
    setLoading(true)
    try {
      const session = await api.login(email, password)
      sessionStorage.setItem('token', session.token)
      sessionStorage.setItem('session', JSON.stringify(session))
      onLogin(session)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Login failed')
    } finally {
      setLoading(false)
    }
  }

  return (
    <main className="login-page">
      <section className="login-intro">
        <span className="logo">₹</span>
        <h1>FixWise</h1>
        <p className="subtitle">Digital Savings &amp; FD Portal</p>
        <p>Manage your savings account, open fixed deposits and see how your money grows.</p>
      </section>
      <form
        className="card login"
        onSubmit={(e) => {
          e.preventDefault()
          void handleLogin()
        }}
      >
        <h2>Sign in</h2>
        <label>
          Email
          <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
        </label>
        <label>
          Password
          <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required />
        </label>
        {error && <p className="error">{error}</p>}
        <button type="submit" disabled={loading}>
          {loading ? 'Signing in…' : 'Sign in'}
        </button>
      </form>
    </main>
  )
}