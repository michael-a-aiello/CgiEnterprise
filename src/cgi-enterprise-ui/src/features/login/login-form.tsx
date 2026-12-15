import {zodResolver} from '@hookform/resolvers/zod'
import {useNavigate} from '@tanstack/react-router'
import {Controller, useForm} from 'react-hook-form'

import {Button} from '@/components/ui/button'
import {Field, FieldError, FieldLabel} from '@/components/ui/field'
import {Input} from '@/components/ui/input'

import {loginSchema} from './login-schema'
import type {LoginValues} from './types'
import {SignInError, useSignIn} from './use-sign-in'

const DEFAULT_LOCK_SECONDS = 300

function describeSignInError(error: SignInError): string {
    switch (error.kind) {
        case 'invalid':
            return 'Invalid user name or password.'
        case 'locked': {
            const minutes = Math.max(1, Math.ceil((error.retryAfterSeconds ?? DEFAULT_LOCK_SECONDS) / 60))
            return `Too many failed sign-in attempts. Try again in ${minutes} ${minutes === 1 ? 'minute' : 'minutes'}.`
        }
        case 'network':
            return 'Could not reach the server. Try again.'
    }
}

export function LoginForm() {
    const navigate = useNavigate()
    const signIn = useSignIn()

    const form = useForm<LoginValues>({
        resolver: zodResolver(loginSchema),
        defaultValues: {userName: '', password: ''},
    })

    function onSubmit(values: LoginValues) {
        signIn.mutate(values, {
            onSuccess: () => navigate({to: '/'}),
            onError: (error) => {
                if (error.kind !== 'network') {
                    form.resetField('password')
                }
            },
        })
    }

    return (
        <form onSubmit={form.handleSubmit(onSubmit)} className="w-full max-w-sm space-y-4">
            <Controller
                name="userName"
                control={form.control}
                render={({field, fieldState}) => (
                    <Field data-invalid={fieldState.invalid}>
                        <FieldLabel htmlFor="userName">User name</FieldLabel>
                        <Input
                            {...field}
                            id="userName"
                            autoComplete="username"
                            autoFocus
                            aria-invalid={fieldState.invalid}
                        />
                        <FieldError errors={[fieldState.error]}/>
                    </Field>
                )}
            />

            <Controller
                name="password"
                control={form.control}
                render={({field, fieldState}) => (
                    <Field data-invalid={fieldState.invalid}>
                        <FieldLabel htmlFor="password">Password</FieldLabel>
                        <Input
                            {...field}
                            id="password"
                            type="password"
                            autoComplete="current-password"
                            aria-invalid={fieldState.invalid}
                        />
                        <FieldError errors={[fieldState.error]}/>
                    </Field>
                )}
            />

            {signIn.error && (
                <p role="alert" className="text-sm text-destructive">
                    {describeSignInError(signIn.error)}
                </p>
            )}

            <Button type="submit" className="w-full" disabled={signIn.isPending}>
                Sign in
            </Button>
        </form>
    )
}