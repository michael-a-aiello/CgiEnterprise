import { useQuery } from '@tanstack/react-query'

import type { CurrentUser } from './types'

export const currentUserQueryKey = ['auth', 'me'] as const

export async function fetchCurrentUser(): Promise<CurrentUser | null> {
    const response = await fetch('/api/auth/me')

    if (response.status === 401) {
        return null
    }

    if (!response.ok) {
        throw new Error(`Failed to load current user: ${response.status}`)
    }

    return (await response.json()) as CurrentUser
}

export function useCurrentUser() {
    return useQuery<CurrentUser | null>({
        queryKey: currentUserQueryKey,
        queryFn: fetchCurrentUser,
        retry: false,
    })
}
