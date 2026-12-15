type HomeBannerProps = {
    title: string
    description: string
}

export function HomeBanner({ title, description }: HomeBannerProps) {
    return (
        <header className="relative flex h-[100px] min-h-[100px] items-center bg-home-banner px-6 pt-4 pb-5 after:absolute after:inset-x-0 after:bottom-0 after:h-1 after:bg-home-banner-accent after:content-['']">
            <div className="flex min-h-[76px] items-center gap-4 text-sm text-home-banner-text">
                <h1 className="shrink-0 text-xl leading-none font-medium whitespace-nowrap text-home-banner-title">
                    {title}
                </h1>
                <p>{description}</p>
            </div>
        </header>
    )
}
