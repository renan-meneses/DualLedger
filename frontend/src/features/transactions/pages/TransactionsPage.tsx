import { useEffect, useState } from 'react'
import { api } from '../../../shared/api/client'
import type { Transaction } from '../../../shared/types'
import { DataTable } from '../../../shared/components/DataTable'

export function TransactionsPage() {
  const [transactions, setTransactions] = useState<Transaction[]>([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const load = async () => {
      const accounts = await api.accounts.list()
      const all: Transaction[] = []
      for (const acc of accounts) {
        const result = await api.transactions.listByAccount(acc.id)
        all.push(...result.items)
      }
      all.sort((a, b) => new Date(b.competenceDate).getTime() - new Date(a.competenceDate).getTime())
      setTransactions(all)
    }
    load().finally(() => setLoading(false))
  }, [])

  if (loading) return <p>Loading...</p>

  return (
    <div className="space-y-4">
      <h2 className="text-2xl font-bold" style={{ color: 'var(--color-text)' }}>Transactions</h2>
      <DataTable
        columns={[
          { key: 'date', header: 'Date', render: t => new Date(t.competenceDate).toLocaleDateString() },
          { key: 'description', header: 'Description', render: t => t.description },
          { key: 'type', header: 'Type', render: t => (
            <span style={{ color: t.type === 'Credit' ? 'var(--color-success)' : 'var(--color-danger)' }}>
              {t.type}
            </span>
          ), hideOnMobile: true },
          { key: 'amount', header: 'Amount', render: t => `R$ ${t.amount.toFixed(2)}` },
          { key: 'installment', header: 'Installment', render: t =>
            t.totalInstallments > 1 ? `${t.currentInstallment}/${t.totalInstallments}` : '-',
            hideOnMobile: true },
          { key: 'status', header: 'Status', render: t => t.status, hideOnMobile: true },
        ]}
        data={transactions}
        keyExtractor={t => t.id}
        emptyMessage="No transactions yet."
      />
    </div>
  )
}
