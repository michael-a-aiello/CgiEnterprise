import { useMutation, useQueryClient } from '@tanstack/react-query'
import { useNavigate } from '@tanstack/react-router'

import { currentUserQueryKey } from './use-current-user'

export function useSignOut() {
    const queryClient = useQueryClient()
    const navigate = useNavigate()

    return useMutation<void, Error, void>({
        mutationFn: async () => {
            const response = await fetch('/api/auth/logout', { method: 'POST' })

            if (!response.ok) {
                throw new Error(`Sign-out failed: ${response.status}`)
            }
        },
        onSuccess: () => {
            queryClient.setQueryData(currentUserQueryKey, null)
            navigate({ to: '/login' })
        },
    })
}
