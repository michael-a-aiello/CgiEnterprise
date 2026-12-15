import { Button } from '@/components/ui/button'
import { Select } from '@/components/ui/select'

export const pageSizeOptions = [10, 25, 50] as const

const pageSizeSelectOptions = pageSizeOptions.map((size) => ({ value: size, label: String(size) }))

type TicketsPaginationProps = {
    page: number
    pageSize: number
    totalCount: number
    totalPages: number
    onPageChange: (page: number) => void
    onPageSizeChange: (pageSize: number) => void
}

export function TicketsPagination({
    page,
    pageSize,
    totalCount,
    totalPages,
    onPageChange,
    onPageSizeChange,
}: TicketsPaginationProps) {
    const firstItem = totalCount === 0 ? 0 : page * pageSize + 1
    const lastItem = Math.min((page + 1) * pageSize, totalCount)
    const hasPrevious = page > 0
    const hasNext = page + 1 < totalPages

    return (
        <div className="flex flex-wrap items-center justify-between gap-3 pt-3 text-sm text-text-muted">
            <label className="flex items-center gap-2">
                Rows per page
                <Select
                    aria-label="Rows per page"
                    options={pageSizeSelectOptions}
                    value={pageSize}
                    onValueChange={onPageSizeChange}
                />
            </label>
            <span>
                {firstItem}–{lastItem} of {totalCount}
            </span>
            <div className="flex items-center gap-2">
                <Button
                    variant="outline"
                    size="sm"
                    disabled={!hasPrevious}
                    onClick={() => onPageChange(page - 1)}
                >
                    Previous
                </Button>
                <span>
                    Page {totalPages === 0 ? 0 : page + 1} of {totalPages}
                </span>
                <Button variant="outline" size="sm" disabled={!hasNext} onClick={() => onPageChange(page + 1)}>
                    Next
                </Button>
            </div>
        </div>
    )
}
