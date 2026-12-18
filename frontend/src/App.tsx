import { useState } from 'react'
import Login from './pages/Login'
import Dashboard from './pages/Dashboard'
import type { LoginResponse } from './api'

function loadSession(): LoginResponse | null {
  const saved = sessionStorage.getItem('session')
  return saved ? (JSON.parse(saved) as LoginResponse) : null
}

function App() {
  const [session, setSession] = useState<LoginResponse | null>(loadSession)

  function handleLogout() {
    sessionStorage.clear()
    setSession(null)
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
      {session.role === 'Customer' ? <Dashboard /> : <p>Admin panel coming in Step 8…</p>}
    </main>
  )
}

export default App