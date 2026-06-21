import { useProfile } from '../../../app/providers'
import { StatCard } from '../../../shared/components/StatCard'

export function DashboardPage() {
  const { profile, activeProfile, activeCompanyId } = useProfile()

  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold" style={{ color: 'var(--color-text)' }}>
          Dashboard
        </h2>
        <p className="text-sm" style={{ color: 'var(--color-text-secondary)' }}>
          {activeProfile === 'personal' ? 'Personal Finance' : `Corporate - ${profile?.companies.find(c => c.id === activeCompanyId)?.registeredName}`}
        </p>
      </div>

      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <StatCard title="Total Balance" value="R$ 0,00" variant="success" />
        <StatCard title="Credit Cards" value="0" icon="💳" />
        <StatCard title="Pending Invoices" value="0" variant="danger" />
        <StatCard title="Monthly Expenses" value="R$ 0,00" />
      </div>

      <div
        className="rounded-xl p-6 border text-center"
        style={{ backgroundColor: 'var(--color-surface)', borderColor: 'var(--color-border)' }}
      >
        <p style={{ color: 'var(--color-text-secondary)' }}>
          {activeProfile === 'personal'
            ? 'Manage your personal accounts, credit cards, and track expenses.'
            : 'Manage corporate accounts, process pró-labore, and track business finances.'}
        </p>
      </div>
    </div>
  )
}
