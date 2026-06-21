export interface User {
  id: string
  name: string
  email: string
  themePreference: 'light' | 'dark'
}

export interface Company {
  id: string
  userId: string
  registeredName: string
  taxId: string
}

export interface Account {
  id: string
  userId: string
  companyId: string | null
  name: string
  type: 'Checking' | 'Savings'
  balance: number
}

export interface CreditCard {
  id: string
  accountId: string
  name: string
  limitTotal: number
  limitAvailable: number
  closingDay: number
  dueDay: number
}

export interface Invoice {
  id: string
  creditCardId: string
  monthReference: number
  yearReference: number
  dueDate: string
  status: 'Open' | 'Closed' | 'Paid'
  totalAmount: number
}

export interface Transaction {
  id: string
  accountId: string
  invoiceId: string | null
  categoryId: string | null
  amount: number
  type: 'Credit' | 'Debit'
  competenceDate: string
  paymentDate: string | null
  status: 'Pending' | 'Posted' | 'Cancelled'
  currentInstallment: number
  totalInstallments: number
  description: string
}

export interface ProfileInfo {
  userId: string
  userName: string
  email: string
  companies: Company[]
  isPersonalActive: boolean
}

export interface PaginatedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
}

export type ProfileType = 'personal' | 'corporate'
