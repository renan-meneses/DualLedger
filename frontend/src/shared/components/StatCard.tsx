import type { ReactNode } from 'react'

interface StatCardProps {
  title: string
  value: string
  icon?: ReactNode
  variant?: 'default' | 'success' | 'danger'
}

export function StatCard({ title, value, icon, variant = 'default' }: StatCardProps) {
  const accentColor = variant === 'success'
    ? 'var(--color-success)'
    : variant === 'danger'
    ? 'var(--color-danger)'
    : 'var(--color-primary)'

  return (
    <div
      className="rounded-xl p-4 border flex items-center gap-4"
      style={{ backgroundColor: 'var(--color-surface)', borderColor: 'var(--color-border)' }}
    >
      {icon && <div style={{ color: accentColor }} className="text-2xl">{icon}</div>}
      <div>
        <p className="text-xs font-medium" style={{ color: 'var(--color-text-secondary)' }}>{title}</p>
        <p className="text-xl font-bold" style={{ color: accentColor }}>{value}</p>
      </div>
    </div>
  )
}
