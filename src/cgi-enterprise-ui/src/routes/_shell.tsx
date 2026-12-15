import { createFileRoute, Outlet, redirect } from '@tanstack/react-router'
import { Bug } from 'lucide-react'

import { SiteFooter, type FooterLink } from '@/components/layout/site-footer'
import { SiteHeader } from '@/components/layout/site-header'
import { environmentLabel, reportBugUrl } from '@/config/env'
import { getVisibleNavItems, navItems } from '@/config/nav-items'
import { currentUserQueryKey, fetchCurrentUser, useCurrentUser } from '@/features/login/use-current-user'
import { useSignOut } from '@/features/login/use-sign-out'

const footerLinks: FooterLink[] = reportBugUrl
    ? [{ label: 'Report Bug', href: reportBugUrl, icon: Bug }]
    : []

export const Route = createFileRoute('/_shell')({
    // Fails closed: any error checking the session sends the user to login.
    beforeLoad: async ({ context }) => {
        let user = null
        try {
            user = await context.queryClient.fetchQuery({
                queryKey: currentUserQueryKey,
                queryFn: fetchCurrentUser,
                staleTime: 0,
            })
        } catch {
            user = null
        }

        if (!user) {
            throw redirect({ to: '/login' })
        }
    },
    component: ShellLayout,
})

function ShellLayout() {
    const { data: user } = useCurrentUser()
    const signOut = useSignOut()

    return (
        <div className="flex min-h-screen flex-col">
            <SiteHeader
                items={getVisibleNavItems(navItems, user?.roles ?? [])}
                showSettings
                userName={user?.firstName || user?.userName}
                onSignOut={user ? () => signOut.mutate() : undefined}
            />
            <main className="flex flex-1 flex-col">
                <Outlet />
            </main>
            <SiteFooter environmentLabel={environmentLabel} links={footerLinks} />
        </div>
    )
}