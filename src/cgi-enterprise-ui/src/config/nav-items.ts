export type NavItem = {
    label: string
    href: string
    // Item is shown only when the user holds at least one of these roles. Omit for all signed-in users.
    requiredRoles?: string[]
}

export const navItems: NavItem[] = [
    { label: 'Tickets', href: '/tickets' },
    { label: 'Timesheet', href: '/timekeeping' },
    { label: 'Inquiries', href: '/inquiries' },
    { label: 'Assignments', href: '/amt' },
    { label: 'Reports', href: '/reports' },
    { label: 'Swivel', href: '/swivel', requiredRoles: ['SuperAdmin', 'Swivel'] },
    { label: 'Admin', href: '/admin/home', requiredRoles: ['SuperAdmin', 'Admin'] },
]

// Filters nav items to those the given roles may see. Server-side authorization is still required on each endpoint.
export function getVisibleNavItems(items: NavItem[], roles: string[]): NavItem[] {
    return items.filter(
        (item) => !item.requiredRoles || item.requiredRoles.some((role) => roles.includes(role)),
    )
}
