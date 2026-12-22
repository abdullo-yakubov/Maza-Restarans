import { type HTMLAttributes } from 'react';
import { cn } from '../lib/cn';

export function Avatar({ className, children, ...props }: HTMLAttributes<HTMLDivElement>) {
  return (
    <div
      className={cn(
        'flex h-8 w-8 flex-shrink-0 items-center justify-center rounded-full bg-lapis-100 text-sm font-semibold text-lapis-700 dark:bg-lapis-700 dark:text-cream-100',
        className,
      )}
      {...props}
    >
      {children}
    </div>
  );
}
