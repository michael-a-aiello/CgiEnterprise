import type { LucideIcon } from 'lucide-react'

export type NavItem = {
    label: string
    href: string
    icon?: LucideIcon
    // Set true to hide the item unless the user has the Admin role
    requiresAdmin?: boolean
}

// Empty until feature pages exist. Each feature adds its entries here.
export const navItems: NavItem[] = []
