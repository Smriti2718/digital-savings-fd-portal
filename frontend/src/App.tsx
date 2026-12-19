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
    <main className="container">
      <header className="topbar">
        <span>
          Welcome, <strong>{session.fullName}</strong> ({session.role})
        </span>
        <button onClick={handleLogout}>Sign out</button>
      </header>

      {session.role === 'Customer' ? (
        <>
          <nav className="tabs">
            <button className={page === 'account' ? '' : 'secondary'} onClick={() => setPage('account')}>
              Savings account
            </button>
            <button className={page === 'fds' ? '' : 'secondary'} onClick={() => setPage('fds')}>
              Fixed deposits
            </button>
          </nav>
          {page === 'account' ? <Dashboard /> : <FixedDeposits />}
        </>
      ) : (
        <AdminPanel />
      )}
    </main>
  )
}

export default App