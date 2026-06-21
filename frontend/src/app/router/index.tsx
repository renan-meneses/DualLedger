import { createBrowserRouter, Navigate } from 'react-router-dom'
import { Layout } from '../../shared/components/Layout'
import { ProtectedRoute } from '../../shared/components/ProtectedRoute'
import { DashboardPage } from '../../features/dashboard/pages/DashboardPage'
import { AccountsPage } from '../../features/accounts/pages/AccountsPage'
import { CreditCardsPage } from '../../features/credit-cards/pages/CreditCardsPage'
import { TransactionsPage } from '../../features/transactions/pages/TransactionsPage'
import { LoginPage } from '../../features/auth/pages/LoginPage'
import { RegisterPage } from '../../features/auth/pages/RegisterPage'

export const router = createBrowserRouter([
  {
    path: '/login',
    element: <LoginPage />,
  },
  {
    path: '/register',
    element: <RegisterPage />,
  },
  {
    path: '/',
    element: (
      <ProtectedRoute>
        <Layout>
          <DashboardPage />
        </Layout>
      </ProtectedRoute>
    ),
  },
  {
    path: '/accounts',
    element: (
      <ProtectedRoute>
        <Layout>
          <AccountsPage />
        </Layout>
      </ProtectedRoute>
    ),
  },
  {
    path: '/credit-cards',
    element: (
      <ProtectedRoute>
        <Layout>
          <CreditCardsPage />
        </Layout>
      </ProtectedRoute>
    ),
  },
  {
    path: '/transactions',
    element: (
      <ProtectedRoute>
        <Layout>
          <TransactionsPage />
        </Layout>
      </ProtectedRoute>
    ),
  },
  {
    path: '*',
    element: <Navigate to="/" replace />,
  },
])
