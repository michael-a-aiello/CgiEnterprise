import { Link } from '@tanstack/react-router'
import { MobileNav } from '@/components/layout/mobile-nav'
import { SettingsMenu } from '@/components/layout/settings-menu'
import { Button } from '@/components/ui/button'
import type { NavItem } from '@/config/nav-items'

type SiteHeaderProps = {
    items?: NavItem[]
    userName?: string
    showSettings?: boolean
    onSignOut?: () => void
}

export function SiteHeader({
    items = [],
    userName,
    showSettings = false,
    onSignOut,
}: SiteHeaderProps) {
    return (
        <header className="sticky top-0 z-40 flex h-12 items-center border-b border-border bg-card px-4">
            <MobileNav items={items} showSettings={showSettings} />

            <Link to="/" className="ml-2 text-xl font-extrabold text-brand md:ml-0">
                CGI
            </Link>

            <nav className="ml-6 hidden items-center gap-1 min-[900px]:flex">
                {items.map((item) => (
                    <Link
                        key={item.href}
                        to={item.href}
                        className="flex h-12 items-center border-b-2 border-transparent px-3 text-foreground hover:bg-nav-hover"
                        activeProps={{ className: 'border-brand bg-nav-active font-bold' }}
                    >
                        {item.label}
                    </Link>
                ))}
            </nav>

            <div className="ml-auto flex items-center gap-2 text-sm text-foreground">
                {userName && <span className="hidden sm:inline">Welcome, {userName}</span>}
                {showSettings && <SettingsMenu />}
                {showSettings && onSignOut && <div className="h-6 w-px shrink-0 bg-divider" aria-hidden="true" />}
                {onSignOut && (
                    <Button variant="link" size="sm" className="text-link hover:text-link" onClick={onSignOut}>
                        Log out
                    </Button>
                )}
            </div>
        </header>
    )
}
