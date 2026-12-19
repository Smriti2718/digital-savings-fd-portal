import { useState } from 'react'
import Login from './pages/Login'
import Dashboard from './pages/Dashboard'
import FixedDeposits from './pages/FixedDeposits'
import AdminPanel from './pages/AdminPanel'
import type { LoginResponse } from './api'

type Page = 'account' | 'fds'

function loadSession(): LoginResponse | null {
  const saved = sessionStorage.getItem('session')
  return saved ? (JSON.parse(saved) as LoginResponse) : null
}

function App() {
  const [session, setSession] = useState<LoginResponse | null>(loadSession)
  const [page, setPage] = useState<Page>('account')

  function handleLogout() {
    sessionStorage.clear()
    setSession(null)
    setPage('account')
  }

  if (!session) {
    return <Login onLogin={setSession} />
  }

  return (
    <>
      <header className="topbar">
        <div>
          <div className="brand">
            <span className="logo">₹</span>
            <span>Savings &amp; FD Portal</span>
          </div>
          <div className="who">
            {session.fullName}
            <small>{session.role}</small>
          </div>
          <button className="small" onClick={handleLogout}>
            Sign out
          </button>
        </div>
      </header>

      <main className="container">
        {session.role === 'Customer' ? (
          <>
            <nav className="tabs">
              <button aria-current={page === 'account' ? 'page' : undefined} onClick={() => setPage('account')}>
                Savings account
              </button>
              <button aria-current={page === 'fds' ? 'page' : undefined} onClick={() => setPage('fds')}>
                Fixed deposits
              </button>
            </nav>
            {page === 'account' ? <Dashboard /> : <FixedDeposits />}
          </>
        ) : (
          <AdminPanel />
        )}
      </main>
    </>
  )
}

export default App