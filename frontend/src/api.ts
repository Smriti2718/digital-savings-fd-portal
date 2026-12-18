export interface Transaction {
  id: number
  type: string
  amount: number
  balanceAfter: number
  description: string
  createdAt: string
}

export interface AccountSummary {
  accountNumber: string
  balance: number
  recentTransactions: Transaction[]
}

export interface LoginResponse {
  token: string
  expiresAt: string
  fullName: string
  role: 'Customer' | 'Admin'
}

const API_URL = import.meta.env.VITE_API_URL ?? ''

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const token = sessionStorage.getItem('token')

  const response = await fetch(`${API_URL}${path}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
    },
  })

  if (!response.ok) {
    const body = await response.json().catch(() => null)
    throw new Error(body?.error ?? `Request failed (${response.status})`)
  }

  return response.json() as Promise<T>
}

export const api = {
  login: (email: string, password: string) =>
    request<LoginResponse>('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    }),

  getAccount: () => request<AccountSummary>('/api/account'),

  deposit: (amount: number) =>
    request<Transaction>('/api/account/deposit', {
      method: 'POST',
      body: JSON.stringify({ amount }),
    }),

  withdraw: (amount: number) =>
    request<Transaction>('/api/account/withdraw', {
      method: 'POST',
      body: JSON.stringify({ amount }),
    }),
}