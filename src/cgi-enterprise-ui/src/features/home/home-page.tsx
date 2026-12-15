import { useCurrentUser } from '@/features/login/use-current-user'

import { HomeBanner } from './home-banner'
import { HomeTile } from './home-tile'
import { homeTiles } from './home-tiles'
import './home.css'

export function HomePage() {
    const { data: user } = useCurrentUser()
    const roles = user?.roles ?? []

    return (
        <div className="flex flex-1 flex-col bg-home-page">
            <HomeBanner title="CGI Enterprise" description="Choose an application to get started." />

            <div className="mx-auto grid w-full max-w-[1200px] grid-cols-1 gap-7 p-7 min-[600px]:grid-cols-2 min-[900px]:grid-cols-3">
                {homeTiles.map((tile) => (
                    <HomeTile key={tile.href} tile={tile} locked={tile.isLocked(roles)} />
                ))}
            </div>
        </div>
    )
}
