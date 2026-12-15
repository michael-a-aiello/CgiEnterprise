import { useMutation, useQueryClient } from '@tanstack/react-query'

import { currentUserQueryKey } from './use-current-user'
import type { CurrentUser, LoginProblem, LoginValues } from './types'

const DEFAULT_LOCK_SECONDS = 300

export class SignInError extends Error {
    readonly kind: 'invalid' | 'locked' | 'network'
    readonly retryAfterSeconds?: number

    constructor(kind: 'invalid' | 'locked' | 'network', retryAfterSeconds?: number) {
        super(kind)
        this.name = 'SignInError'
        this.kind = kind
        this.retryAfterSeconds = retryAfterSeconds
    }
}

export function useSignIn() {
    const queryClient = useQueryClient()

    return useMutation<CurrentUser, SignInError, LoginValues>({
        onSuccess: (user) => {
            queryClient.setQueryData(currentUserQueryKey, user)
        },
        mutationFn: async ({ userName, password }) => {
            let response: Response

            try {
                response = await fetch('/api/auth/login', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ userName, password }),
                })
            } catch {
                throw new SignInError('network')
            }

            if (response.ok) {
                return (await response.json()) as CurrentUser
            }

            if (response.status === 401) {
                throw new SignInError('invalid')
            }

            if (response.status === 423) {
                const problem = (await response.json().catch(() => ({}))) as LoginProblem
                throw new SignInError('locked', problem.retryAfterSeconds ?? DEFAULT_LOCK_SECONDS)
            }

            throw new SignInError('network')
        },
    })
}