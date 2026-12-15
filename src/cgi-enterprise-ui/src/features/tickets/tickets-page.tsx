import { useEffect, useState } from 'react'
import { useReactTable, getCoreRowModel, type SortingState, type VisibilityState } from '@tanstack/react-table'

import { Button } from '@/components/ui/button'
import {
    DropdownMenu,
    DropdownMenuCheckboxItem,
    DropdownMenuContent,
    DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { Input } from '@/components/ui/input'
import { Select } from '@/components/ui/select'

import { TicketSummary } from './ticket-summary'
import { ticketColumns } from './ticket-columns'
import { TicketsPagination, pageSizeOptions } from './tickets-pagination'
import { TicketsTable } from './tickets-table'
import { useTicketCustomers } from './use-ticket-customers'
import { useTickets } from './use-tickets'
import { ticketTypeFilterLabels, ticketTypeFilters, type TicketTypeFilter, type Ticket } from './types'

const searchDebounceMs = 300
const defaultPageSize = pageSizeOptions[0]
const allCustomersValue = 'all'

const ticketTypeSelectOptions = ticketTypeFilters.map((filter) => ({
    value: filter,
    label: ticketTypeFilterLabels[filter],
}))

export function TicketsPage() {
    const [searchInput, setSearchInput] = useState('')
    const [searchTerm, setSearchTerm] = useState('')
    const [ticketTypeFilter, setTicketTypeFilter] = useState<TicketTypeFilter>('AllOpenTickets')
    const [customerId, setCustomerId] = useState<string | null>(null)
    const { data: customers } = useTicketCustomers()
    const customerSelectOptions = [
        { value: allCustomersValue, label: 'All customers' },
        ...(customers ?? []).map((customer) => ({
            value: customer.customerId,
            label: customer.displayName,
        })),
    ]
    const [page, setPage] = useState(0)
    const [pageSize, setPageSize] = useState<number>(defaultPageSize)
    const [sorting, setSorting] = useState<SortingState>([])
    // In-memory only. Column settings move to user settings later, not web storage.
    const [columnVisibility, setColumnVisibility] = useState<VisibilityState>({})

    useEffect(() => {
        const timer = window.setTimeout(() => {
            setSearchTerm(searchInput.trim())
            setPage(0)
        }, searchDebounceMs)

        return () => window.clearTimeout(timer)
    }, [searchInput])

    const activeSort = sorting[0]
    const { data, isLoading, isError } = useTickets({
        page,
        pageSize,
        sortField: activeSort?.id ?? null,
        sortOrder: activeSort?.desc ? 'desc' : 'asc',
        searchTerm,
        ticketTypeFilter,
        customerId,
    })

    const items: Ticket[] = data?.items ?? []
    const totalPages = data?.totalPages ?? 0

    const table = useReactTable({
        data: items,
        columns: ticketColumns,
        state: { sorting, columnVisibility },
        onSortingChange: (updater) => {
            setSorting(updater)
            setPage(0)
        },
        onColumnVisibilityChange: setColumnVisibility,
        getCoreRowModel: getCoreRowModel(),
        manualSorting: true,
        manualPagination: true,
        pageCount: totalPages,
    })

    return (
        <section className="flex flex-col gap-5">
            <header className="flex flex-col gap-1">
                <h1 className="text-2xl font-semibold text-text">Tickets</h1>
            </header>

            <TicketSummary
                activeCount={data?.activeCount}
                assignedCount={data?.assignedCount}
                onHoldCount={data?.onHoldCount}
                totalOpenCount={data?.totalOpenCount}
            />

            <div className="flex flex-wrap items-center gap-3">
                <Input
                    type="search"
                    aria-label="Search tickets"
                    placeholder="Search tickets"
                    value={searchInput}
                    onChange={(event) => setSearchInput(event.target.value)}
                    className="max-w-xs"
                />
                <Select
                    aria-label="Ticket type"
                    options={ticketTypeSelectOptions}
                    value={ticketTypeFilter}
                    onValueChange={(filter) => {
                        setTicketTypeFilter(filter)
                        setPage(0)
                    }}
                />
                <Select
                    aria-label="Customer"
                    options={customerSelectOptions}
                    value={customerId ?? allCustomersValue}
                    onValueChange={(value) => {
                        setCustomerId(value === allCustomersValue ? null : value)
                        setPage(0)
                    }}
                />
                <DropdownMenu>
                    <DropdownMenuTrigger render={<Button variant="outline" size="sm" />}>
                        Columns
                    </DropdownMenuTrigger>
                    <DropdownMenuContent align="end">
                        {table.getAllLeafColumns().map((column) => (
                            <DropdownMenuCheckboxItem
                                key={column.id}
                                checked={column.getIsVisible()}
                                onCheckedChange={(checked) => column.toggleVisibility(checked)}
                            >
                                {typeof column.columnDef.header === 'string' ? column.columnDef.header : column.id}
                            </DropdownMenuCheckboxItem>
                        ))}
                    </DropdownMenuContent>
                </DropdownMenu>
            </div>

            {isError && (
                <p role="alert" className="text-sm text-destructive">
                    Tickets could not be loaded. Please try again.
                </p>
            )}

            <TicketsTable table={table} isLoading={isLoading} />

            <TicketsPagination
                page={page}
                pageSize={pageSize}
                totalCount={data?.totalCount ?? 0}
                totalPages={totalPages}
                onPageChange={setPage}
                onPageSizeChange={(size) => {
                    setPageSize(size)
                    setPage(0)
                }}
            />
        </section>
    )
}
