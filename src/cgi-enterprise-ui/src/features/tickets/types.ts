// Mirrors the K2 ticket type filters. Values match the enum names the API expects.
export const ticketTypeFilters = [
    'AllOpenTickets',
    'AllTickets',
    'NewTickets',
    'CompletedTickets',
    'QaRequests',
] as const

export type TicketTypeFilter = (typeof ticketTypeFilters)[number]

export const ticketTypeFilterLabels: Record<TicketTypeFilter, string> = {
    AllOpenTickets: 'All Open Tickets',
    AllTickets: 'All Tickets',
    NewTickets: 'New Tickets',
    CompletedTickets: 'Completed Tickets',
    QaRequests: 'QA Requests',
}

export type TicketSortOrder = 'asc' | 'desc'

export type TicketsSearchRequest = {
    page: number
    pageSize: number
    sortField: string | null
    sortOrder: TicketSortOrder
    searchTerm: string
    ticketTypeFilter: TicketTypeFilter
    customerId: string | null
}

export type CustomerOption = {
    customerId: string
    displayName: string
}

export type Ticket = {
    ticketId: string
    ticketDisplayName: number | null
    snowId: string
    ticketTypeName: string
    departmentName: string
    applicationName: string
    statusName: string
    ticketSummary: string
    ticketDescription: string
    ticketComment: string
    modifiedDate: string | null
}

export type TicketsSearchResponse = {
    items: Ticket[]
    totalCount: number
    page: number
    pageSize: number
    totalPages: number
    activeCount: number
    assignedCount: number
    onHoldCount: number
    totalOpenCount: number
}
