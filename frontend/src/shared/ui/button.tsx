import { forwardRef, type ButtonHTMLAttributes } from 'react';
import { cva, type VariantProps } from 'class-variance-authority';
import { cn } from '../lib/cn';

const buttonVariants = cva(
  'inline-flex items-center justify-center gap-2 whitespace-nowrap rounded-full text-sm font-semibold transition-all active:scale-[0.97] disabled:pointer-events-none disabled:opacity-50 cursor-pointer focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-saffron-500 focus-visible:ring-offset-2',
  {
    variants: {
      variant: {
        default: 'bg-lapis-700 text-cream-50 hover:bg-lapis-900 shadow-warm-sm hover:shadow-warm-md',
        accent: 'bg-saffron-500 text-lapis-900 hover:bg-saffron-700 hover:text-cream-50 shadow-warm-sm hover:shadow-warm-md',
        secondary: 'bg-[var(--color-surface)] text-[var(--color-text)] border border-[var(--color-border)] hover:bg-[var(--color-border)]/40',
        ghost: 'hover:bg-[var(--color-border)]/40 text-[var(--color-text)]',
        outline: 'border border-[var(--color-border)] bg-transparent hover:bg-[var(--color-border)]/30 text-[var(--color-text)]',
        danger: 'bg-pomegranate-500 text-cream-50 hover:bg-pomegranate-700 shadow-warm-sm',
      },
      size: {
        default: 'h-10 px-4',
        sm: 'h-8 px-3 text-xs',
        lg: 'h-12 px-6 text-base',
        icon: 'h-10 w-10',
      },
    },
    defaultVariants: { variant: 'default', size: 'default' },
  },
);

export interface ButtonProps
  extends ButtonHTMLAttributes<HTMLButtonElement>,
    VariantProps<typeof buttonVariants> {}

export const Button = forwardRef<HTMLButtonElement, ButtonProps>(
  ({ className, variant, size, ...props }, ref) => (
    <button ref={ref} className={cn(buttonVariants({ variant, size }), className)} {...props} />
  ),
);
Button.displayName = 'Button';
