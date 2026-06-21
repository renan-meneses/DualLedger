import { useEffect, useState } from 'react'
import { api } from '../../../shared/api/client'
import type { CreditCard } from '../../../shared/types'
import { DataTable } from '../../../shared/components/DataTable'

export function CreditCardsPage() {
  const [cards, setCards] = useState<CreditCard[]>([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const load = async () => {
      const accounts = await api.accounts.list()
      const allCards: CreditCard[] = []
      for (const acc of accounts) {
        const accCards = await api.creditCards.listByAccount(acc.id)
        allCards.push(...accCards)
      }
      setCards(allCards)
    }
    load().finally(() => setLoading(false))
  }, [])

  if (loading) return <p>Loading...</p>

  return (
    <div className="space-y-4">
      <h2 className="text-2xl font-bold" style={{ color: 'var(--color-text)' }}>Credit Cards</h2>
      <DataTable
        columns={[
          { key: 'name', header: 'Name', render: c => c.name },
          { key: 'limit', header: 'Total Limit', render: c => `R$ ${c.limitTotal.toFixed(2)}`, hideOnMobile: true },
          { key: 'available', header: 'Available', render: c => `R$ ${c.limitAvailable.toFixed(2)}` },
          { key: 'closing', header: 'Closing', render: c => `Day ${c.closingDay}`, hideOnMobile: true },
          { key: 'due', header: 'Due', render: c => `Day ${c.dueDay}`, hideOnMobile: true },
        ]}
        data={cards}
        keyExtractor={c => c.id}
        emptyMessage="No credit cards registered."
      />
    </div>
  )
}
