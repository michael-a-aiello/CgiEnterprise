import { cn } from '@/lib/utils'

type TicketStatusChipProps = {
    status: string
}

// Only the statuses with a color token get a chip. Others render as plain text.
const statusStyles: Record<string, string> = {
    active: 'bg-tickets-status-active',
    assigned: 'bg-tickets-status-assigned',
    'on hold': 'bg-tickets-status-hold',
}

export function TicketStatusChip({ status }: TicketStatusChipProps) {
    const style = statusStyles[status.trim().toLowerCase()]

    if (!style) {
        return <span>{status}</span>
    }

    return (
        <span
            className={cn(
                'inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-semibold text-tickets-status-text',
                style,
            )}
        >
            {status}
        </span>
    )
}
