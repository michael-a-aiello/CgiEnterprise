import { createFileRoute } from '@tanstack/react-router'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Input } from '@/components/ui/input'

export const Route = createFileRoute('/_shell/')({
    component: HomePage,
})

function HomePage() {
    return (
        <main className="mx-auto max-w-md p-8">
            <Card>
                <CardHeader>
                    <CardTitle>CgiEnterprise</CardTitle>
                </CardHeader>
                <CardContent className="flex flex-col gap-4">
                    <Input placeholder="Search" />
                    <Button>Continue</Button>
                </CardContent>
            </Card>
        </main>
    )
}