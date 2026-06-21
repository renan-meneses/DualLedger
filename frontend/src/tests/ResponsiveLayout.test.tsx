import { describe, it, expect } from 'vitest'
import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { ThemeProvider } from '../app/providers/ThemeProvider'
import { AuthProvider } from '../app/providers/AuthProvider'
import { ProfileProvider, useProfile } from '../app/providers/ProfileProvider'
import { Layout } from '../shared/components/Layout'
import { useEffect, type ReactNode } from 'react'
import type { ProfileInfo } from '../shared/types'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'

const mockProfile: ProfileInfo = {
  userId: 'user-1',
  userName: 'John Doe',
  email: 'john@example.com',
  isPersonalActive: true,
  companies: [
    { id: 'comp-1', userId: 'user-1', registeredName: 'Tech Corp', taxId: '12.345.678/0001-90' },
  ],
}

function ProfileInitializer({ children }: { children: ReactNode }) {
  const { setProfile } = useProfile()
  useEffect(() => { setProfile(mockProfile) }, [])
  return <>{children}</>
}

const queryClient = new QueryClient()

function renderLayout() {
  return render(
    <MemoryRouter>
      <QueryClientProvider client={queryClient}>
        <ThemeProvider>
          <AuthProvider>
            <ProfileProvider>
              <ProfileInitializer>
                <Layout><div>Content</div></Layout>
              </ProfileInitializer>
            </ProfileProvider>
          </AuthProvider>
        </ThemeProvider>
      </QueryClientProvider>
    </MemoryRouter>
  )
}

describe('Responsive Layout', () => {
  it('renders both desktop and mobile navigation elements', () => {
    renderLayout()

    const dashboardLinks = screen.getAllByText('Dashboard')
    expect(dashboardLinks.length).toBe(2)

    expect(screen.getByText('DualLedger')).toBeInTheDocument()
    expect(screen.getByText('Content')).toBeInTheDocument()
  })

  it('renders profile switcher with PF and PJ buttons', () => {
    renderLayout()
    expect(screen.getByText(/PF - John Doe/)).toBeInTheDocument()
    expect(screen.getByText(/PJ - Tech Corp/)).toBeInTheDocument()
  })

  it('renders theme toggle button', () => {
    renderLayout()
    expect(screen.getByRole('button', { name: /toggle theme/i })).toBeInTheDocument()
  })

  it('renders main content area', () => {
    renderLayout()
    const main = document.querySelector('main')
    expect(main).toBeInTheDocument()
    expect(main!.textContent).toContain('Content')
  })

  it('renders all navigation links', () => {
    renderLayout()
    expect(screen.getAllByText('Accounts').length).toBe(2)
    expect(screen.getAllByText('Cards').length).toBe(2)
    expect(screen.getAllByText('Transactions').length).toBe(2)
  })
})
