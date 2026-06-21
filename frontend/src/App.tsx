import { ThemeProvider, ProfileProvider, AuthProvider } from './app/providers'
import { RouterProvider } from 'react-router-dom'
import { router } from './app/router'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'

const queryClient = new QueryClient()

export default function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <ThemeProvider>
        <AuthProvider>
          <ProfileProvider>
            <RouterProvider router={router} />
          </ProfileProvider>
        </AuthProvider>
      </ThemeProvider>
    </QueryClientProvider>
  )
}
