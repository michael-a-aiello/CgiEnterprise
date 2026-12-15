import { Link } from '@tanstack/react-router'
import { Lock } from '@phosphor-icons/react'

import { cn } from '@/lib/utils'

import type { HomeTile as HomeTileConfig } from './home-tiles'

type HomeTileProps = {
    tile: HomeTileConfig
    locked: boolean
}

const tileBase =
    'home-tile relative mb-5 flex h-22 w-full items-center gap-[18px] overflow-hidden rounded-xl border border-home-tile-border bg-home-tile px-[22px] py-5 no-underline'

export function HomeTile({ tile, locked }: HomeTileProps) {
    const Icon = tile.icon

    const content = (
        <>
            <span className="relative inline-flex shrink-0 text-home-tile-icon">
                <Icon size={36} weight="duotone" aria-hidden="true" />
                {locked && (
                    <span className="absolute -right-1.5 -bottom-1.5 flex size-[22px] items-center justify-center rounded-full border-[1.5px] border-home-tile bg-home-lock text-home-lock-text shadow-[0_2px_4px_rgb(0_0_0/0.2)]">
                        <Lock size={14} weight="bold" aria-hidden="true" />
                    </span>
                )}
            </span>
            <span className="flex flex-col">
                <span className="text-xl font-semibold text-home-tile-title">{tile.title}</span>
                <span className="mt-1 text-sm text-home-tile-text">{tile.description}</span>
            </span>
        </>
    )

    if (locked) {
        return (
            <span
                className={cn(tileBase, 'cursor-not-allowed')}
                aria-disabled="true"
                title="You do not have access to this section"
            >
                {content}
            </span>
        )
    }

    return (
        <Link to={tile.href} className={cn(tileBase, 'home-tile--link cursor-pointer')}>
            {content}
        </Link>
    )
}
