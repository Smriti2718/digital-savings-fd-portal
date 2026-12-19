export interface Transaction {
  id: number
  type: string
  isCredit: boolean
  amount: number
  balanceAfter: number
  description: string
  createdAt: string
}

export interface AccountSummary {
  accountNumber: string
  balance: number
  annualInterestRate: number
  accruedInterest: number
  recentTransactions: Transaction[]
}

export interface BalancePoint {
  date: string
  balance: number
}

export interface LoginResponse {
  token: string
  expiresAt: string
  fullName: string
  role: 'Customer' | 'Admin'
}

export interface RateSlab {
  minMonths: number
  maxMonths: number
  rate: number
}

export interface FdProduct {
  minAmount: number
  maxAmount: number
  prematurePenaltyPercent: number
  rateSlabs: RateSlab[]
}

export interface FdQuote {
  principal: number
  tenureMonths: number
  annualInterestRate: number
  startDate: string
  maturityDate: string
  maturityAmount: number
  interestEarned: number
}

export interface FixedDeposit {
  id: number
  fdNumber: string
  principal: number
  annualInterestRate: number
  tenureMonths: number
  startDate: string
  maturityDate: string
  maturityAmount: number
  status: 'Active' | 'Matured' | 'ClosedPremature'
  closedOn: string | null
  payoutAmount: number | null
  penaltyAmount: number | null
}

export interface ClosureQuote {
  daysHeld: number
  applicableRate: number
  interestPaid: number
  penaltyAmount: number
  payoutAmount: number
}

export interface CustomerRow {
  id: number
  fullName: string
  email: string
  accountNumber: string
  balance: number
  annualInterestRate: number
  accruedInterest: number
  activeFdCount: number
  activeFdPrincipal: number
  totalDeposits: number
}

export interface ActiveFdRow {
  id: number
  fdNumber: string
  customerName: string
  accountNumber: string
  principal: number
  annualInterestRate: number
  tenureMonths: number
  startDate: string
  maturityDate: string
  maturityAmount: number
  daysToMaturity: number
}

export interface DepositReport {
  asOfDate: string
  customerCount: number
  totalSavingsBalance: number
  totalAccruedInterest: number
  activeFdCount: number
  totalActiveFdPrincipal: number
  totalActiveFdMaturityValue: number
  totalDeposits: number
}

export interface BankClock {
  bankDate: string
  offsetDays: number
  canAdvance: boolean
}

export interface InterestRun {
  id: number
  runAt: string
  asOfDate: string
  triggeredBy: string
  accountsAccrued: number
  interestAccrued: number
  accountsCredited: number
  interestCredited: number
  fdsMatured: number
  fdPayout: number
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

    // Token expired or invalid: log out and go back to the login page.
  if (response.status === 401 && token) {
    sessionStorage.clear()
    window.location.reload()
  }

  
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

  balanceHistory: () => request<BalancePoint[]>('/api/account/balance-history'),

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

  getFdProduct: () => request<FdProduct>('/api/fixed-deposits/product'),

  quoteFd: (amount: number, tenureMonths: number) =>
    request<FdQuote>(`/api/fixed-deposits/quote?amount=${amount}&tenureMonths=${tenureMonths}`),

  listFds: () => request<FixedDeposit[]>('/api/fixed-deposits'),

  openFd: (amount: number, tenureMonths: number) =>
    request<FixedDeposit>('/api/fixed-deposits', {
      method: 'POST',
      body: JSON.stringify({ amount, tenureMonths }),
    }),

  closureQuote: (id: number) => request<ClosureQuote>(`/api/fixed-deposits/${id}/closure-quote`),

  closeFd: (id: number) =>
    request<FixedDeposit>(`/api/fixed-deposits/${id}/close`, { method: 'POST' }),

  adminCustomers: () => request<CustomerRow[]>('/api/admin/customers'),

  adminActiveFds: () => request<ActiveFdRow[]>('/api/admin/fixed-deposits/active'),

  adminDepositReport: () => request<DepositReport>('/api/admin/reports/deposits'),

  getClock: () => request<BankClock>('/api/admin/clock'),

  advanceClock: (days: number) =>
    request<BankClock>('/api/admin/clock/advance', {
      method: 'POST',
      body: JSON.stringify({ days }),
    }),

  runInterest: () => request<InterestRun>('/api/admin/interest/run', { method: 'POST' }),

  interestRuns: () => request<InterestRun[]>('/api/admin/interest/runs'),
}