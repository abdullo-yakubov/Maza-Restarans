import { forwardRef, type HTMLAttributes } from 'react';
import { cn } from '../lib/cn';

export const Card = forwardRef<HTMLDivElement, HTMLAttributes<HTMLDivElement>>(
  ({ className, ...props }, ref) => (
    <div
      ref={ref}
      className={cn(
        'rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] text-[var(--color-text)] shadow-warm-sm',
        className,
      )}
      {...props}
    />
  ),
);
Card.displayName = 'Card';
