import { describe, it, expect } from 'vitest'
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { ThemeProvider, useTheme } from '../app/providers/ThemeProvider'

function TestConsumer() {
  const { theme, toggle } = useTheme()
  return (
    <div>
      <span data-testid="theme-value">{theme}</span>
      <button data-testid="toggle-btn" onClick={toggle}>Toggle</button>
    </div>
  )
}

describe('ThemeProvider', () => {
  it('renders with light theme by default', () => {
    render(
      <ThemeProvider>
        <TestConsumer />
      </ThemeProvider>
    )
    expect(screen.getByTestId('theme-value')).toHaveTextContent('light')
  })

  it('toggles theme on button click', async () => {
    const user = userEvent.setup()
    render(
      <ThemeProvider>
        <TestConsumer />
      </ThemeProvider>
    )
    await user.click(screen.getByTestId('toggle-btn'))
    expect(screen.getByTestId('theme-value')).toHaveTextContent('dark')
  })

  it('persists theme to localStorage', async () => {
    const user = userEvent.setup()
    localStorage.clear()
    render(
      <ThemeProvider>
        <TestConsumer />
      </ThemeProvider>
    )
    await user.click(screen.getByTestId('toggle-btn'))
    expect(localStorage.getItem('dualledger-theme')).toBe('dark')
  })
})
