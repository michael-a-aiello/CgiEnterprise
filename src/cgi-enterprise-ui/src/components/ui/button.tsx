import { Button as ButtonPrimitive } from "@base-ui/react/button"
import { cva, type VariantProps } from "class-variance-authority"
import { cn } from "cn"

const buttonVariants = cva(
  "group/button inline-flex shrink-0 items-center justify-center rounded-lg border border-(--btn-edge) bg-clip-padding shadow-(--btn-shadow) text-sm font-medium whitespace-nowrap transition-all outline-none select-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 active:not-aria-[haspopup]:translate-y-px disabled:pointer-events-none disabled:opacity-50 aria-invalid:border-destructive aria-invalid:ring-3 aria-invalid:ring-destructive/20 [&_svg]:pointer-events-none [&_svg]:shrink-0 [&_svg:not([class*='size-'])]:size-4",
  {
    variants: {
      variant: {
        default:
          "btn-gradient text-(--btn-primary-text) [--btn-top:var(--btn-primary-top)] [--btn-mid:var(--btn-primary-mid)] [--btn-bottom:var(--btn-primary-bottom)] hover:brightness-95",
        outline:
          "border-border bg-background hover:bg-muted hover:text-foreground aria-expanded:bg-muted aria-expanded:text-foreground",
        secondary:
          "btn-gradient text-(--btn-secondary-text) [--btn-top:var(--btn-secondary-top)] [--btn-mid:var(--btn-secondary-mid)] [--btn-bottom:var(--btn-secondary-bottom)] hover:brightness-95",
        info: "btn-gradient text-(--btn-info-text) [--btn-top:var(--btn-info-top)] [--btn-mid:var(--btn-info-mid)] [--btn-bottom:var(--btn-info-bottom)] hover:brightness-95",
        success:
          "btn-gradient text-(--btn-success-text) [--btn-top:var(--btn-success-top)] [--btn-mid:var(--btn-success-mid)] [--btn-bottom:var(--btn-success-bottom)] hover:brightness-95",
        warning:
          "btn-gradient text-(--btn-warning-text) [--btn-top:var(--btn-warning-top)] [--btn-mid:var(--btn-warning-mid)] [--btn-bottom:var(--btn-warning-bottom)] hover:brightness-95",
        error:
          "btn-gradient text-(--btn-error-text) [--btn-top:var(--btn-error-top)] [--btn-mid:var(--btn-error-mid)] [--btn-bottom:var(--btn-error-bottom)] hover:brightness-95",
        dark: "btn-gradient text-(--btn-dark-text) [--btn-top:var(--btn-dark-top)] [--btn-mid:var(--btn-dark-mid)] [--btn-bottom:var(--btn-dark-bottom)] hover:brightness-95",
        light:
          "btn-gradient text-(--btn-light-text) [--btn-top:var(--btn-light-top)] [--btn-mid:var(--btn-light-mid)] [--btn-bottom:var(--btn-light-bottom)] hover:brightness-95",
        ghost:
          "border-transparent shadow-none hover:bg-muted hover:text-foreground aria-expanded:bg-muted aria-expanded:text-foreground",
        destructive:
          "bg-destructive/10 text-destructive hover:bg-destructive/20 focus-visible:border-destructive/40 focus-visible:ring-destructive/20",
        link: "border-transparent shadow-none text-primary underline-offset-4 hover:underline",
      },
      size: {
        default:
          "h-8 gap-1.5 px-2.5 has-data-[icon=inline-end]:pr-2 has-data-[icon=inline-start]:pl-2",
        xs: "h-6 gap-1 rounded-[min(var(--radius-md),10px)] px-2 text-xs in-data-[slot=button-group]:rounded-lg has-data-[icon=inline-end]:pr-1.5 has-data-[icon=inline-start]:pl-1.5 [&_svg:not([class*='size-'])]:size-3",
        sm: "h-7 gap-1 rounded-[min(var(--radius-md),12px)] px-2.5 text-[0.8rem] in-data-[slot=button-group]:rounded-lg has-data-[icon=inline-end]:pr-1.5 has-data-[icon=inline-start]:pl-1.5 [&_svg:not([class*='size-'])]:size-3.5",
        lg: "h-9 gap-1.5 px-2.5 has-data-[icon=inline-end]:pr-2 has-data-[icon=inline-start]:pl-2",
        icon: "size-8",
        "icon-xs":
          "size-6 rounded-[min(var(--radius-md),10px)] in-data-[slot=button-group]:rounded-lg [&_svg:not([class*='size-'])]:size-3",
        "icon-sm":
          "size-7 rounded-[min(var(--radius-md),12px)] in-data-[slot=button-group]:rounded-lg",
        "icon-lg": "size-9",
      },
    },
    defaultVariants: {
      variant: "default",
      size: "default",
    },
  }
)

function Button({
  className,
  variant = "default",
  size = "default",
  ...props
}: ButtonPrimitive.Props & VariantProps<typeof buttonVariants>) {
  return (
    <ButtonPrimitive
      data-slot="button"
      className={cn(buttonVariants({ variant, size, className }))}
      {...props}
    />
  )
}

export { Button }
