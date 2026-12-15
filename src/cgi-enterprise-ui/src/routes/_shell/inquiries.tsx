import { createFileRoute } from '@tanstack/react-router'

import { PlaceholderPage } from '@/components/layout/placeholder-page'

export const Route = createFileRoute('/_shell/inquiries')({
    component: () => <PlaceholderPage title="Inquiries" />,
})
