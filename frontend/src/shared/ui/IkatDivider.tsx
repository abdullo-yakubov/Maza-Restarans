import { type HTMLAttributes } from 'react';
import { cn } from '../lib/cn';

/** Geometric Tajik ikat/suzani motif. Use sparingly: section breaks, empty states. */
export function IkatDivider({ className, ...props }: HTMLAttributes<HTMLDivElement>) {
  return (
    <div className={cn('flex justify-center text-saffron-500/60', className)} aria-hidden="true" {...props}>
      <svg width="220" height="16" viewBox="0 0 220 16" fill="none" xmlns="http://www.w3.org/2000/svg">
        <defs>
          <pattern id="ikat-tile" width="22" height="16" patternUnits="userSpaceOnUse">
            <path d="M11 1 L20 8 L11 15 L2 8 Z" stroke="currentColor" strokeWidth="1.2" fill="none" />
            <circle cx="11" cy="8" r="1.4" fill="currentColor" />
          </pattern>
        </defs>
        <rect width="220" height="16" fill="url(#ikat-tile)" />
      </svg>
    </div>
  );
}

export function IkatBadge({ className, ...props }: HTMLAttributes<HTMLDivElement>) {
  return (
    <div className={cn('text-saffron-500/70', className)} aria-hidden="true" {...props}>
      <svg width="64" height="64" viewBox="0 0 64 64" fill="none" xmlns="http://www.w3.org/2000/svg">
        <rect x="2" y="2" width="60" height="60" rx="12" stroke="currentColor" strokeWidth="1.5" />
        <path d="M32 12 L46 32 L32 52 L18 32 Z" stroke="currentColor" strokeWidth="1.5" fill="none" />
        <circle cx="32" cy="32" r="6" stroke="currentColor" strokeWidth="1.5" />
      </svg>
    </div>
  );
}
