import { useState } from 'react'
import Login from './pages/Login'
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
      <p>Dashboard coming in Step 5c…</p>
    </main>
  )
}

export default App