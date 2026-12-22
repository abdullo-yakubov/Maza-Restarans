export default function RouteFallback() {
  return (
    <div className="flex min-h-screen items-center justify-center bg-[var(--color-bg)]" aria-busy="true" aria-live="polite">
      <div className="h-8 w-8 animate-pulse rounded-full bg-[var(--color-border)]" />
    </div>
  );
}
