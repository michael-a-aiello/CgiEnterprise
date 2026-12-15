import { createFileRoute } from '@tanstack/react-router'

import { SettingsMenu } from '@/components/layout/settings-menu'
import { LoginForm } from '@/features/login/login-form'

export const Route = createFileRoute('/login')({
    component: LoginPage,
})

function LoginPage() {
    return (
        <main className="relative flex min-h-screen flex-col items-center justify-start gap-6 px-4 pt-[12vh] pb-4">
            <div className="absolute right-4 top-4 text-foreground">
                <SettingsMenu />
            </div>
            <div className="w-full max-w-lg mb-4">
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="26 26 504 126" className="block h-auto w-full" role="img" aria-labelledby="title desc">

                    <title id="title">CGI San Diego Portal</title>
                    <desc id="desc">CGI red wordmark-inspired lettering, a coastal technology symbol, and San Diego Portal text.</desc>
                    <g transform="translate(20 20)">
                        <circle cx="69" cy="70" r="58" fill="#E31937" opacity=".08"/>
                        <path d="M22 90 Q46 58 70 90 T118 90" fill="none" stroke="#E31937" stroke-width="7" stroke-linecap="round"/>
                        <path d="M29 107 Q49 89 69 107 T109 107" fill="none" stroke="#E31937" stroke-width="4" stroke-linecap="round" opacity=".65"/>
                        <path d="M69 27 V57 M46 35 L56 61 M92 35 L82 61" fill="none" stroke="#E31937" stroke-width="4" stroke-linecap="round"/>
                        <circle cx="69" cy="67" r="7" fill="#E31937"/>
                        <circle cx="22" cy="90" r="5" fill="#E31937"/><circle cx="118" cy="90" r="5" fill="#E31937"/>
                    </g>
                    <text x="163" y="90" font-family="Arial, Helvetica, sans-serif" font-size="72" font-weight="800" letter-spacing="-5" fill="#E31937">CGI</text>
                    <rect x="332" y="43" width="3" height="83" rx="1.5" fill="#D4D8DE"/>
                    <text x="357" y="77" font-family="Arial, Helvetica, sans-serif" font-size="34" font-weight="700" fill="#273343">San Diego</text>
                    <text x="359" y="113" font-family="Arial, Helvetica, sans-serif" font-size="27" font-weight="400" letter-spacing="4" fill="#64748B">PORTAL</text>
                </svg>
            </div>
            <LoginForm />
        </main>
    )
}