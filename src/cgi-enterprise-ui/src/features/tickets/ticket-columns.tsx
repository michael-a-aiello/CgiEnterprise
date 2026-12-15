import type { ColumnDef } from '@tanstack/react-table'

import { TicketStatusChip } from './ticket-status-chip'
import type { Ticket } from './types'

// Column ids match the sort fields the API accepts, so sorting maps straight through.
export const ticketColumns: ColumnDef<Ticket>[] = [
    { id: 'ticketDisplayName', accessorKey: 'ticketDisplayName', header: 'K2 #' },
    { id: 'snowId', accessorKey: 'snowId', header: 'Customer Ticket' },
    { id: 'ticketTypeName', accessorKey: 'ticketTypeName', header: 'Ticket Type' },
    { id: 'departmentName', accessorKey: 'departmentName', header: 'Department' },
    { id: 'applicationName', accessorKey: 'applicationName', header: 'Application' },
    {
        id: 'statusName',
        accessorKey: 'statusName',
        header: 'Status',
        cell: ({ getValue }) => <TicketStatusChip status={String(getValue() ?? '')} />,
    },
    {
        id: 'modifiedDate',
        accessorKey: 'modifiedDate',
        header: 'Last Edit Date',
        cell: ({ getValue }) => formatDate(getValue() as string | null),
    },
    { id: 'ticketSummary', accessorKey: 'ticketSummary', header: 'Ticket Summary' },
    { id: 'ticketDescription', accessorKey: 'ticketDescription', header: 'Ticket Description' },
    { id: 'ticketComment', accessorKey: 'ticketComment', header: 'Ticket Comment' },
]

function formatDate(value: string | null): string {
    if (!value) {
        return ''
    }

    const date = new Date(value)
    return Number.isNaN(date.getTime()) ? value : date.toLocaleDateString()
}
