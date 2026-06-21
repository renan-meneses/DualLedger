import { useTheme } from '../../app/providers'

export function ThemeToggle() {
  const { theme, toggle } = useTheme()
  return (
    <button
      onClick={toggle}
      className="p-2 rounded-lg border"
      style={{ borderColor: 'var(--color-border)', color: 'var(--color-text)' }}
      aria-label="Toggle theme"
    >
      {theme === 'light' ? '🌙' : '☀️'}
    </button>
  )
}
