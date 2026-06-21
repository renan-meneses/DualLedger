import type { ProfileInfo, Account, CreditCard, Transaction, Invoice, PaginatedResult } from '../types'

const BASE_URL = '/api'

let authToken: string | null = null

export function setAuthToken(token: string | null) {
  authToken = token
}

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const headers: Record<string, string> = { 'Content-Type': 'application/json' }
  if (authToken) headers['Authorization'] = `Bearer ${authToken}`
  if (options?.headers) Object.assign(headers, options.headers)

  const res = await fetch(`${BASE_URL}${path}`, { ...options, headers })
  if (!res.ok) {
    const body = await res.json().catch(() => null)
    throw new Error(body?.error ?? `Request failed: ${res.statusText}`)
  }
  return res.json()
}

async function requestVoid(path: string, options?: RequestInit): Promise<void> {
  const headers: Record<string, string> = { 'Content-Type': 'application/json' }
  if (authToken) headers['Authorization'] = `Bearer ${authToken}`
  if (options?.headers) Object.assign(headers, options.headers)

  const res = await fetch(`${BASE_URL}${path}`, { ...options, headers })
  if (!res.ok) {
    const body = await res.json().catch(() => null)
    throw new Error(body?.error ?? `Request failed: ${res.statusText}`)
  }
}

export const api = {
  auth: {
    login: (email: string, password: string) =>
      request<{ userId: string; name: string; email: string; token: string }>('/auth/login', {
        method: 'POST',
        body: JSON.stringify({ email, password }),
      }),
    register: (name: string, email: string, password: string) =>
      request<{ userId: string; name: string; email: string; token: string }>('/auth/register', {
        method: 'POST',
        body: JSON.stringify({ name, email, password }),
      }),
    me: () =>
      request<{ userId: string; name: string; email: string; token: string }>('/auth/me'),
  },

  profile: {
    get: () => request<ProfileInfo>('/profile'),
    updateTheme: (theme: string) =>
      requestVoid('/profile/theme', {
        method: 'PATCH',
        body: JSON.stringify({ theme }),
      }),
  },

  accounts: {
    list: () => request<Account[]>('/accounts/me'),
    listByUser: (userId: string) =>
      request<Account[]>(`/accounts/user/${userId}`),
    listByCompany: (companyId: string) =>
      request<Account[]>(`/accounts/company/${companyId}`),
    create: (data: { name: string; type: string; companyId?: string | null }) =>
      request<Account>('/accounts', {
        method: 'POST',
        body: JSON.stringify(data),
      }),
  },

  creditCards: {
    listByAccount: (accountId: string) =>
      request<CreditCard[]>(`/creditcards/account/${accountId}`),
    create: (accountId: string, name: string, limitTotal: number, closingDay: number, dueDay: number) =>
      request<CreditCard>(`/creditcards?accountId=${accountId}&name=${encodeURIComponent(name)}&limitTotal=${limitTotal}&closingDay=${closingDay}&dueDay=${dueDay}`, { method: 'POST' }),
    purchase: (data: { creditCardId: string; amount: number; description: string; purchaseDate: string; categoryId?: string | null; totalInstallments?: number }) =>
      request<Invoice>('/creditcards/purchase', {
        method: 'POST',
        body: JSON.stringify(data),
      }),
  },

  transactions: {
    listByAccount: (accountId: string, page = 1, pageSize = 20) =>
      request<PaginatedResult<Transaction>>(`/transactions/account/${accountId}?page=${page}&pageSize=${pageSize}`),
    create: (data: { accountId: string; amount: number; type: string; competenceDate: string; description: string; categoryId?: string | null; totalInstallments?: number }) =>
      request<Transaction>('/transactions', { method: 'POST', body: JSON.stringify(data) }),
    bridge: (data: { sourceAccountId: string; targetAccountId: string; amount: number; description: string; competenceDate: string; operationType: string }) =>
      request<{ outflow: Transaction; inflow: Transaction }>('/transactions/bridge', {
        method: 'POST',
        body: JSON.stringify(data),
      }),
  },

  invoices: {
    listByCreditCard: (creditCardId: string) =>
      request<Invoice[]>(`/invoices/credit-card/${creditCardId}`),
    getTransactions: (invoiceId: string) =>
      request<Transaction[]>(`/invoices/${invoiceId}/transactions`),
  },
}
