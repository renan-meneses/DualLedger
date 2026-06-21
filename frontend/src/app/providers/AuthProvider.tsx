import { createContext, useContext, useState, useCallback, useEffect, type ReactNode } from 'react'
import { api, setAuthToken } from '../../shared/api/client'

interface User {
  userId: string
  name: string
  email: string
}

interface AuthContextType {
  user: User | null
  token: string | null
  isAuthenticated: boolean
  isLoading: boolean
  login: (email: string, password: string) => Promise<void>
  register: (name: string, email: string, password: string) => Promise<void>
  logout: () => void
}

const AuthContext = createContext<AuthContextType | null>(null)

function loadStoredToken(): string | null {
  try {
    return localStorage.getItem('dualledger_token')
  } catch {
    return null
  }
}

function storeToken(token: string | null) {
  if (token) {
    localStorage.setItem('dualledger_token', token)
  } else {
    localStorage.removeItem('dualledger_token')
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null)
  const [token, setToken] = useState<string | null>(loadStoredToken)
  const [isLoading, setIsLoading] = useState(true)

  useEffect(() => {
    const stored = loadStoredToken()
    if (stored) {
      setAuthToken(stored)
      api.auth.me()
        .then(u => {
          setUser(u)
          setToken(stored)
        })
        .catch(() => {
          storeToken(null)
          setAuthToken(null)
          setToken(null)
        })
        .finally(() => setIsLoading(false))
    } else {
      setIsLoading(false)
    }
  }, [])

  const login = useCallback(async (email: string, password: string) => {
    const res = await api.auth.login(email, password)
    storeToken(res.token)
    setAuthToken(res.token)
    setToken(res.token)
    setUser({ userId: res.userId, name: res.name, email: res.email })
  }, [])

  const register = useCallback(async (name: string, email: string, password: string) => {
    const res = await api.auth.register(name, email, password)
    storeToken(res.token)
    setAuthToken(res.token)
    setToken(res.token)
    setUser({ userId: res.userId, name: res.name, email: res.email })
  }, [])

  const logout = useCallback(() => {
    storeToken(null)
    setAuthToken(null)
    setToken(null)
    setUser(null)
  }, [])

  return (
    <AuthContext.Provider value={{
      user, token, isAuthenticated: !!user,
      isLoading, login, register, logout,
    }}>
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth(): AuthContextType {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used within AuthProvider')
  return ctx
}
