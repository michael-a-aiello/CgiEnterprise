import { createFileRoute } from '@tanstack/react-router'

import { PlaceholderPage } from '@/components/layout/placeholder-page'

export const Route = createFileRoute('/_shell/amt')({
    component: () => <PlaceholderPage title="Assignments" />,
})
