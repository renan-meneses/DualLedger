import { useEffect, useState } from 'react'
import { api } from '../../../shared/api/client'
import type { Account } from '../../../shared/types'
import { DataTable } from '../../../shared/components/DataTable'

export function AccountsPage() {
  const [accounts, setAccounts] = useState<Account[]>([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    api.accounts.list()
      .then(setAccounts)
      .finally(() => setLoading(false))
  }, [])

  if (loading) return <p>Loading...</p>

  return (
    <div className="space-y-4">
      <h2 className="text-2xl font-bold" style={{ color: 'var(--color-text)' }}>Accounts</h2>
      <DataTable
        columns={[
          { key: 'name', header: 'Name', render: a => a.name },
          { key: 'type', header: 'Type', render: a => a.type, hideOnMobile: true },
          { key: 'profile', header: 'Profile', render: a => a.companyId ? 'Corporate' : 'Personal', hideOnMobile: true },
          { key: 'balance', header: 'Balance', render: a => `R$ ${a.balance.toFixed(2)}` },
        ]}
        data={accounts}
        keyExtractor={a => a.id}
        emptyMessage="No accounts found. Create one to get started."
      />
    </div>
  )
}
