import { type HTMLAttributes } from 'react';
import { cva, type VariantProps } from 'class-variance-authority';
import { cn } from '../lib/cn';

const badgeVariants = cva(
  'inline-flex items-center gap-1 rounded-pill px-2.5 py-0.5 text-xs font-semibold',
  {
    variants: {
      variant: {
        default: 'bg-saffron-100 text-saffron-700 dark:bg-saffron-500/15 dark:text-saffron-300',
        success: 'bg-halal/10 text-halal dark:bg-halal/20 dark:text-green-300',
        halal: 'bg-halal text-cream-50',
        accent: 'bg-pomegranate-500 text-cream-50',
        muted: 'bg-[var(--color-border)]/50 text-[var(--color-text-muted)]',
        outline: 'border border-[var(--color-border)] text-[var(--color-text-muted)]',
      },
    },
    defaultVariants: { variant: 'default' },
  },
);

export interface BadgeProps extends HTMLAttributes<HTMLSpanElement>, VariantProps<typeof badgeVariants> {}

export function Badge({ className, variant, ...props }: BadgeProps) {
  return <span className={cn(badgeVariants({ variant }), className)} {...props} />;
}
