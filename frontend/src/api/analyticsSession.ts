const STORAGE_KEY = 'maza-analytics-session';

// One id per browser session (cleared with sessionStorage), sent on every API request so the
// backend can correlate search -> view -> booking/review events into a funnel. Must match the
// header name the backend reads in AnalyticsSessionExtensions.GetAnalyticsSessionId.
export const ANALYTICS_SESSION_HEADER = 'X-Session-Id';

export function getAnalyticsSessionId(): string {
  let id = sessionStorage.getItem(STORAGE_KEY);
  if (!id) {
    id = crypto.randomUUID();
    sessionStorage.setItem(STORAGE_KEY, id);
  }
  return id;
}
