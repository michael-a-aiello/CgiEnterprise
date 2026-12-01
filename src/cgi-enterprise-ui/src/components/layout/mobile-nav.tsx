import { Link } from '@tanstack/react-router'
import { Menu } from 'lucide-react'
import { Button } from '@/components/ui/button'
import {
    Sheet,
    SheetClose,
    SheetContent,
    SheetTitle,
    SheetTrigger,
} from '@/components/ui/sheet'
import type { NavItem } from '@/config/nav-items'
import { useTheme } from '@/components/theme/use-theme'
import { THEMES, type ThemeId } from '@/config/themes'

type MobileNavProps = {
    items: NavItem[]
    showSettings: boolean
}

export function MobileNav({ items, showSettings }: MobileNavProps) {
    const { theme, setTheme } = useTheme()

    if (items.length === 0 && !showSettings) return null

    return (
        <Sheet>
            <SheetTrigger
                render={
                    <Button variant="ghost" size="icon" className="md:hidden" aria-label="Open menu" />
                }
            >
                <Menu />
            </SheetTrigger>
            <SheetContent side="left">
                <SheetTitle className="px-4 pt-4 text-foreground">Menu</SheetTitle>
                <nav className="flex flex-col gap-1 p-2">
                    {items.map((item) => (
                        <SheetClose
                            key={item.href}
                            render={
                                <Link
                                    to={item.href}
                                    className="flex items-center gap-2 rounded-md px-3 py-2 text-foreground hover:bg-accent"
                                    activeProps={{ className: 'font-bold bg-accent' }}
                                />
                            }
                        >
                            {item.icon && <item.icon className="size-4" />}
                            {item.label}
                        </SheetClose>
                    ))}
                </nav>
                {showSettings && (
                    <div className="flex flex-col gap-1 border-t border-border p-2">
                        <span className="px-3 py-1 text-xs font-semibold text-muted-foreground">Theme</span>
                        {THEMES.map((t) => (
                            <button
                                key={t.id}
                                type="button"
                                onClick={() => setTheme(t.id as ThemeId)}
                                aria-pressed={theme === t.id}
                                className={`flex items-center gap-2 rounded-md px-3 py-2 text-left text-foreground hover:bg-accent ${theme === t.id ? 'font-bold bg-accent' : ''}`}
                            >
                                {t.label}
                            </button>
                        ))}
                        <span className="mt-2 flex cursor-not-allowed items-center rounded-md px-3 py-2 text-muted-foreground opacity-50">
                            User Settings
                        </span>
                    </div>
                )}
            </SheetContent>
        </Sheet>
    )
}
