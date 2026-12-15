import * as React from "react"
import { cn } from "cn"

export type SelectOption<TValue extends string | number> = {
  value: TValue
  label: string
  disabled?: boolean
}

type SelectProps<TValue extends string | number> = Omit<
  React.ComponentProps<"select">,
  "value" | "onChange" | "defaultValue"
> & {
  options: ReadonlyArray<SelectOption<TValue>>
  value: TValue
  onValueChange: (value: TValue) => void
  "aria-label": string
}

function Select<TValue extends string | number>({
  options,
  value,
  onValueChange,
  className,
  ...props
}: SelectProps<TValue>) {
  return (
    <select
      data-slot="select"
      value={String(value)}
      onChange={(event) => {
        const selected = options.find(
          (option) => String(option.value) === event.target.value
        )
        if (selected) {
          onValueChange(selected.value)
        }
      }}
      className={cn(
        "h-8 min-w-0 rounded-lg border border-[var(--form-input-border)] bg-[var(--form-input-bg)] px-2.5 py-1 text-sm text-[var(--form-input-text)] transition-colors outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 disabled:pointer-events-none disabled:cursor-not-allowed disabled:opacity-50",
        className
      )}
      {...props}
    >
      {options.map((option) => (
        <option
          key={String(option.value)}
          value={String(option.value)}
          disabled={option.disabled}
        >
          {option.label}
        </option>
      ))}
    </select>
  )
}

export { Select }
