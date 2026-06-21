import type { ReactNode } from 'react'

interface Column<T> {
  key: string
  header: string
  render: (item: T) => ReactNode
  hideOnMobile?: boolean
}

interface DataTableProps<T> {
  columns: Column<T>[]
  data: T[]
  keyExtractor: (item: T) => string
  emptyMessage?: string
}

export function DataTable<T>({ columns, data, keyExtractor, emptyMessage = 'No data' }: DataTableProps<T>) {
  if (data.length === 0) {
    return (
      <p className="text-center py-8" style={{ color: 'var(--color-text-secondary)' }}>
        {emptyMessage}
      </p>
    )
  }

  return (
    <div className="overflow-x-auto -mx-4 md:mx-0">
      <table className="w-full text-sm" style={{ color: 'var(--color-text)' }}>
        <thead>
          <tr className="border-b" style={{ borderColor: 'var(--color-border)' }}>
            {columns.map(col => (
              <th
                key={col.key}
                className={`text-left p-3 font-medium ${col.hideOnMobile ? 'hide-on-mobile' : ''}`}
                style={{ color: 'var(--color-text-secondary)' }}
              >
                {col.header}
              </th>
            ))}
          </tr>
        </thead>
        <tbody>
          {data.map(item => (
            <tr
              key={keyExtractor(item)}
              className="border-b"
              style={{ borderColor: 'var(--color-border)' }}
            >
              {columns.map(col => (
                <td
                  key={col.key}
                  className={`p-3 ${col.hideOnMobile ? 'hide-on-mobile' : ''}`}
                >
                  {col.render(item)}
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
