import { createContext, useContext, useState, useEffect, useRef, type ReactNode } from 'react'
import { useAuth } from './AuthProvider'
import { api } from '../../shared/api/client'
import type { ProfileInfo, ProfileType } from '../../shared/types'

interface ProfileContextType {
  profile: ProfileInfo | null
  setProfile: (p: ProfileInfo) => void
  activeProfile: ProfileType
  activeCompanyId: string | null
  setActiveProfile: (t: ProfileType) => void
  setActiveCompanyId: (id: string | null) => void
}

const ProfileContext = createContext<ProfileContextType | null>(null)

export function ProfileProvider({ children }: { children: ReactNode }) {
  const { isAuthenticated } = useAuth()
  const [profile, setProfile] = useState<ProfileInfo | null>(null)
  const [activeProfile, setActiveProfile] = useState<ProfileType>('personal')
  const [activeCompanyId, setActiveCompanyId] = useState<string | null>(null)
  const wasAuthed = useRef(false)

  useEffect(() => {
    if (isAuthenticated) {
      wasAuthed.current = true
      api.profile.get()
        .then(setProfile)
        .catch(() => setProfile(null))
    } else if (wasAuthed.current) {
      wasAuthed.current = false
      setProfile(null)
    }
  }, [isAuthenticated])

  return (
    <ProfileContext.Provider value={{
      profile, setProfile,
      activeProfile, activeCompanyId,
      setActiveProfile, setActiveCompanyId,
    }}>
      {children}
    </ProfileContext.Provider>
  )
}

export function useProfile(): ProfileContextType {
  const ctx = useContext(ProfileContext)
  if (!ctx) throw new Error('useProfile must be used within ProfileProvider')
  return ctx
}
