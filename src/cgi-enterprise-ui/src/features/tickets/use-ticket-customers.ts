import { useQuery } from '@tanstack/react-query'

import type { CustomerOption } from './types'

export const ticketCustomersQueryKey = ['tickets', 'customers'] as const

export async function fetchTicketCustomers(): Promise<CustomerOption[]> {
    const response = await fetch('/api/tickets/customers')

    if (!response.ok) {
        throw new Error(`Failed to load customers: ${response.status}`)
    }

    return (await response.json()) as CustomerOption[]
}

export function useTicketCustomers() {
    return useQuery({
        queryKey: ticketCustomersQueryKey,
        queryFn: fetchTicketCustomers,
    })
}
