namespace Maza.Api.Infrastructure;

public static class AnalyticsSessionExtensions
{
    public const string SessionHeaderName = "X-Session-Id";

    // Server-instrumented events (search, view, booking, review, assistant) correlate into a
    // funnel by session, so they need the same session id the client uses when it posts events
    // directly. Falls back to the connection id so ingestion never breaks if the header is
    // missing — that just means the event won't line up with others in the funnel.
    public static string GetAnalyticsSessionId(this HttpContext context)
    {
        if (context.Request.Headers.TryGetValue(SessionHeaderName, out var value) && !string.IsNullOrWhiteSpace(value))
        {
            return value.ToString();
        }

        return context.Connection.Id;
    }
}
