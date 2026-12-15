import {
    ArrowsLeftRight,
    Briefcase,
    ChartLine,
    Clock,
    FileText,
    ShieldCheck,
    Tag,
    type Icon as PhosphorIcon,
} from '@phosphor-icons/react'

export type HomeTile = {
    title: string
    description: string
    icon: PhosphorIcon
    href: string
    // Returns true when the user's roles do not grant access to the tile
    isLocked: (roles: string[]) => boolean
}

const hasAnyRole = (roles: string[], ...required: string[]) =>
    required.some((role) => roles.includes(role))

export const homeTiles: HomeTile[] = [
    {
        title: 'Tickets',
        description: 'Ticket and task management',
        icon: Tag,
        href: '/tickets',
        isLocked: () => false,
    },
    {
        title: 'Timesheet',
        description: 'Record time against tasks',
        icon: Clock,
        href: '/timekeeping',
        isLocked: () => false,
    },
    {
        title: 'Inquiries',
        description: 'Query ticket and time data',
        icon: ChartLine,
        href: '/inquiries',
        isLocked: () => false,
    },
    {
        title: 'Reports',
        description: 'Run reports on K2 data',
        icon: FileText,
        href: '/reports',
        isLocked: () => false,
    },
    {
        title: 'Swivel',
        description: 'Transfer K2 updates to and from ServiceNow',
        icon: ArrowsLeftRight,
        href: '/swivel',
        isLocked: (roles) => !hasAnyRole(roles, 'SuperAdmin', 'Swivel'),
    },
    {
        title: 'Assignments',
        description: 'Assignment management',
        icon: Briefcase,
        href: '/amt',
        isLocked: () => false,
    },
    {
        title: 'Admin Panel',
        description: 'Administer K2 reference data',
        icon: ShieldCheck,
        href: '/admin/home',
        isLocked: (roles) => !hasAnyRole(roles, 'SuperAdmin', 'Admin'),
    },
]
