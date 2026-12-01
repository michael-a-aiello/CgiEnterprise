import type { LucideIcon } from 'lucide-react'

export type FooterLink = {
    label: string
    href: string
    icon?: LucideIcon
    // Defaults to true for http(s) links; external links open in a new tab
    external?: boolean
}

type SiteFooterProps = {
    copyrightText?: string
    environmentLabel?: string
    links?: FooterLink[]
}

export function SiteFooter({
    copyrightText = `© CGI Inc. | ${new Date().getFullYear()} - K2`,
    environmentLabel,
    links = [],
}: SiteFooterProps) {
    return (
        <footer className="mt-auto flex flex-col gap-2 border-t border-border bg-footer px-4 py-3 text-sm text-muted-foreground sm:flex-row sm:items-center sm:justify-between">
            <span>{copyrightText}</span>

            {environmentLabel && (
                <span className="font-semibold text-foreground">{environmentLabel}</span>
            )}

            {links.length > 0 && (
                <nav className="flex flex-wrap items-center gap-4">
                    {links.map((link) => {
                        const isExternal = link.external ?? /^https?:\/\//.test(link.href)
                        const Icon = link.icon
                        return (
                            <a
                                key={link.href}
                                href={link.href}
                                target={isExternal ? '_blank' : undefined}
                                rel={isExternal ? 'noopener noreferrer' : undefined}
                                className="flex items-center gap-1 text-brand hover:underline"
                            >
                                {Icon && <Icon className="size-4" />}
                                {link.label}
                            </a>
                        )
                    })}
                </nav>
            )}
        </footer>
    )
}
