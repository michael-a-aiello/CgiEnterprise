export type LoginValues = {
    userName: string
    password: string
}

export type CurrentUser = {
    id: string
    userName: string
    firstName?: string | null
    roles: string[]
}

export type LoginProblem = {
    title?: string
    status?: number
    retryAfterSeconds?: number
}