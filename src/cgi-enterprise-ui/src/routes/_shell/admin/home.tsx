import { createFileRoute } from '@tanstack/react-router'

import { PlaceholderPage } from '@/components/layout/placeholder-page'

export const Route = createFileRoute('/_shell/admin/home')({
    component: () => <PlaceholderPage title="Admin Panel" />,
})
