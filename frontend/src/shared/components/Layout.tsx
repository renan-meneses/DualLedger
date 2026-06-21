import { type ReactNode } from 'react'
import { ProfileSwitcher } from './ProfileSwitcher'
import { ThemeToggle } from './ThemeToggle'
import { Navbar } from './Navbar'
import { useAuth } from '../../app/providers/AuthProvider'

interface LayoutProps {
  children: ReactNode
}

export function Layout({ children }: LayoutProps) {
  const { user, logout } = useAuth()

  return (
    <div className="min-h-screen flex flex-col" style={{ backgroundColor: 'var(--color-bg)' }}>
      <header
        className="sticky top-0 z-50 border-b px-4 py-3 flex items-center justify-between gap-4"
        style={{ backgroundColor: 'var(--color-surface)', borderColor: 'var(--color-border)' }}
      >
        <div className="flex items-center gap-4 overflow-x-auto">
          <h1 className="text-lg font-bold whitespace-nowrap" style={{ color: 'var(--color-primary)' }}>
            DualLedger
          </h1>
          <ProfileSwitcher />
        </div>
        <div className="flex items-center gap-3 shrink-0">
          {user && (
            <span className="text-sm hidden sm:inline" style={{ color: 'var(--color-text-secondary)' }}>
              {user.name}
            </span>
          )}
          <ThemeToggle />
          <button
            onClick={logout}
            className="text-sm px-3 py-1.5 rounded-lg transition-colors"
            style={{ color: 'var(--color-text-secondary)', border: '1px solid var(--color-border)' }}
          >
            Logout
          </button>
        </div>
      </header>
      <div className="flex-1 flex gap-6 p-4 md:p-6 max-w-7xl mx-auto w-full pb-20 md:pb-6">
        <Navbar />
        <main className="flex-1 min-w-0">
          {children}
        </main>
      </div>
    </div>
  )
}
