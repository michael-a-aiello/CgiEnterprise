type PlaceholderPageProps = {
    title: string
}

// Stand-in for feature pages that are not built yet. The shell supplies the header and footer.
export function PlaceholderPage({ title }: PlaceholderPageProps) {
    return (
        <section className="mx-auto w-full max-w-[1200px] p-7">
            <h1 className="text-2xl font-semibold text-foreground">{title}</h1>
        </section>
    )
}
