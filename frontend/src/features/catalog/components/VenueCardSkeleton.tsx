import { Skeleton } from '../../../shared/ui/skeleton';

export default function VenueCardSkeleton() {
  return (
    <div className="overflow-hidden rounded-card border border-[var(--color-border)] bg-[var(--color-surface)] shadow-warm-sm">
      <Skeleton className="aspect-video w-full rounded-none" />
      <div className="space-y-2 p-4">
        <Skeleton className="h-5 w-2/3" />
        <Skeleton className="h-3 w-1/3" />
        <Skeleton className="h-3 w-1/2" />
      </div>
      <div className="flex gap-2 border-t border-[var(--color-border)] p-3">
        <Skeleton className="h-7 flex-1 rounded-pill" />
        <Skeleton className="h-7 flex-1 rounded-pill" />
      </div>
    </div>
  );
}
