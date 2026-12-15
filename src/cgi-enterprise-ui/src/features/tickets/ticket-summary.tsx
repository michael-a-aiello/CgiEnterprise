type TicketSummaryProps = {
    activeCount?: number
    assignedCount?: number
    onHoldCount?: number
    totalOpenCount?: number
}

const summaryItems = [
    { key: 'active', label: 'Active', tone: 'bg-tickets-status-active' },
    { key: 'assigned', label: 'Assigned', tone: 'bg-tickets-status-assigned' },
    { key: 'onHold', label: 'On Hold', tone: 'bg-tickets-status-hold' },
    { key: 'totalOpen', label: 'Total Open', tone: 'bg-tickets-header' },
] as const

export function TicketSummary({ activeCount, assignedCount, onHoldCount, totalOpenCount }: TicketSummaryProps) {
    const values: Record<(typeof summaryItems)[number]['key'], number | undefined> = {
        active: activeCount,
        assigned: assignedCount,
        onHold: onHoldCount,
        totalOpen: totalOpenCount,
    }

    return (
        <dl className="grid grid-cols-2 gap-3 md:grid-cols-4">
            {summaryItems.map((item) => (
                <div
                    key={item.key}
                    className={`${item.tone} flex flex-col rounded-lg px-4 py-3 text-tickets-status-text`}
                >
                    <dt className="text-sm font-medium">{item.label}</dt>
                    <dd className="text-2xl font-semibold">{values[item.key] ?? '—'}</dd>
                </div>
            ))}
        </dl>
    )
}
