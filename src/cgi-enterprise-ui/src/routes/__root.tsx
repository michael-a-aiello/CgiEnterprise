import { createRootRoute, Outlet } from '@tanstack/react-router'
import { Bug } from 'lucide-react'
import { SiteFooter, type FooterLink } from '@/components/layout/site-footer'
import { SiteHeader } from '@/components/layout/site-header'
import { navItems } from '@/config/nav-items'
import { environmentLabel, reportBugUrl } from '@/config/env'

const footerLinks: FooterLink[] = reportBugUrl
    ? [{ label: 'Report Bug', href: reportBugUrl, icon: Bug }]
    : []

export const Route = createRootRoute({
    component: () => (
        <div className="flex min-h-screen flex-col">
            <SiteHeader items={navItems} showSettings />
            <main className="flex-1">
                <Outlet />
            </main>
            <SiteFooter environmentLabel={environmentLabel} links={footerLinks} />
        </div>
    ),
})