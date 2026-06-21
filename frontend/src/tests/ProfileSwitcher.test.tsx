import { describe, it, expect } from 'vitest'
import { render, screen } from '@testing-library/react'
import { ProfileProvider, useProfile } from '../app/providers/ProfileProvider'
import { AuthProvider } from '../app/providers/AuthProvider'
import { ProfileSwitcher } from '../shared/components/ProfileSwitcher'
import { useEffect } from 'react'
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

function ProfileInitializer({ children }: { children: React.ReactNode }) {
  const { setProfile } = useProfile()
  useEffect(() => { setProfile(mockProfile) }, [])
  return <>{children}</>
}

const queryClient = new QueryClient()

describe('ProfileSwitcher', () => {
  it('renders personal and corporate buttons', () => {
    render(
      <QueryClientProvider client={queryClient}>
        <AuthProvider>
          <ProfileProvider>
            <ProfileInitializer>
              <ProfileSwitcher />
            </ProfileInitializer>
          </ProfileProvider>
        </AuthProvider>
      </QueryClientProvider>
    )

    expect(screen.getByText(/PF - John Doe/)).toBeInTheDocument()
    expect(screen.getByText(/PJ - Tech Corp/)).toBeInTheDocument()
  })
})
