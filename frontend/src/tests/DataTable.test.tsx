import { describe, it, expect } from 'vitest'
import { render, screen } from '@testing-library/react'
import { DataTable } from '../shared/components/DataTable'

interface TestItem {
  id: string
  name: string
  value: number
}

const data: TestItem[] = [
  { id: '1', name: 'Item A', value: 100 },
  { id: '2', name: 'Item B', value: 200 },
]

describe('DataTable', () => {
  it('renders headers and data', () => {
    render(
      <DataTable
        columns={[
          { key: 'name', header: 'Name', render: i => i.name },
          { key: 'value', header: 'Value', render: i => i.value.toString() },
        ]}
        data={data}
        keyExtractor={i => i.id}
      />
    )
    expect(screen.getByText('Name')).toBeInTheDocument()
    expect(screen.getByText('Value')).toBeInTheDocument()
    expect(screen.getByText('Item A')).toBeInTheDocument()
    expect(screen.getByText('Item B')).toBeInTheDocument()
  })

  it('shows empty message when no data', () => {
    render(
      <DataTable
        columns={[
          { key: 'name', header: 'Name', render: i => i.name },
        ]}
        data={[] as TestItem[]}
        keyExtractor={i => i.id}
        emptyMessage="Nothing here"
      />
    )
    expect(screen.getByText('Nothing here')).toBeInTheDocument()
  })
})
