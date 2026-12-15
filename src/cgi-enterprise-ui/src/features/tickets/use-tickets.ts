import { keepPreviousData, useQuery } from '@tanstack/react-query'

import type { TicketsSearchRequest, TicketsSearchResponse } from './types'

export const ticketsSearchQueryKey = ['tickets', 'search'] as const

export async function searchTickets(request: TicketsSearchRequest): Promise<TicketsSearchResponse> {
    const response = await fetch('/api/tickets/search', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(request),
    })

    if (!response.ok) {
        throw new Error(`Failed to load tickets: ${response.status}`)
    }

    return (await response.json()) as TicketsSearchResponse
}

export function useTickets(request: TicketsSearchRequest) {
    return useQuery({
        queryKey: [...ticketsSearchQueryKey, request],
        queryFn: () => searchTickets(request),
        placeholderData: keepPreviousData,
    })
}
