import { flexRender, type Table as ReactTable } from '@tanstack/react-table'

import type { Ticket } from './types'

type TicketsTableProps = {
    table: ReactTable<Ticket>
    isLoading: boolean
}

export function TicketsTable({ table, isLoading }: TicketsTableProps) {
    const rows = table.getRowModel().rows
    const visibleColumnCount = table.getVisibleLeafColumns().length

    return (
        <div className="overflow-x-auto rounded-lg border border-border">
            <table className="w-full min-w-[960px] border-collapse text-left text-sm">
                <thead className="bg-tickets-header">
                    {table.getHeaderGroups().map((headerGroup) => (
                        <tr key={headerGroup.id}>
                            {headerGroup.headers.map((header) => {
                                const sorted = header.column.getIsSorted()
                                const sortable = header.column.getCanSort()

                                return (
                                    <th
                                        key={header.id}
                                        scope="col"
                                        aria-sort={
                                            sorted === 'asc' ? 'ascending' : sorted === 'desc' ? 'descending' : undefined
                                        }
                                        className="px-3 py-2.5 font-semibold whitespace-nowrap text-tickets-header-text"
                                
                                    >
                                        {sortable ? (
                                            <button
                                                type="button"
                                                onClick={header.column.getToggleSortingHandler()}
                                                className="cursor-pointer hover:underline"
                                            >
                                                {flexRender(header.column.columnDef.header, header.getContext())}
                                                <span aria-hidden="true" className="ml-1">
                                                    {sorted === 'asc' ? '▲' : sorted === 'desc' ? '▼' : ''}
                                                </span>
                                            </button>
                                        ) : (
                                            flexRender(header.column.columnDef.header, header.getContext())
                                        )}
                                    </th>
                                )
                            })}
                        </tr>
                    ))}
                </thead>
                <tbody>
                    {rows.length === 0 ? (
                        <tr>
                            <td colSpan={visibleColumnCount} className="px-3 py-6 text-center text-text-muted">
                                {isLoading ? 'Loading tickets...' : 'No tickets found.'}
                            </td>
                        </tr>
                    ) : (
                        rows.map((row) => (
                            <tr
                                key={row.id}
                                className="border-t border-border text-text hover:bg-tickets-row-hover"
                            >
                                {row.getVisibleCells().map((cell) => (
                                    <td key={cell.id} className="px-3 py-2.5 align-top">
                                        {flexRender(cell.column.columnDef.cell, cell.getContext())}
                                    </td>
                                ))}
                            </tr>
                        ))
                    )}
                </tbody>
            </table>
        </div>
    )
}
