import { Skeleton } from '../../../shared/ui/skeleton';

export default function VenueDetailSkeleton() {
  return (
    <div className="mx-auto max-w-3xl">
      <Skeleton className="aspect-video w-full rounded-none" />
      <div className="space-y-3 p-4">
        <Skeleton className="h-5 w-24 rounded-pill" />
        <Skeleton className="h-8 w-2/3" />
        <Skeleton className="h-4 w-1/3" />
        <div className="flex gap-2">
          <Skeleton className="h-7 w-20 rounded-pill" />
          <Skeleton className="h-7 w-20 rounded-pill" />
          <Skeleton className="h-7 w-20 rounded-pill" />
        </div>
      </div>
      <div className="flex gap-2 border-y border-[var(--color-border)] p-3">
        {Array.from({ length: 4 }).map((_, i) => (
          <Skeleton key={i} className="h-8 flex-1 rounded-pill" />
        ))}
      </div>
      <div className="space-y-3 p-4">
        <Skeleton className="h-24 w-full" />
        <Skeleton className="h-24 w-full" />
        <Skeleton className="h-24 w-full" />
      </div>
    </div>
  );
}
