namespace Maza.Application.Common;

public static class AnalyticsEventTypes
{
    public const string Search = "search";
    public const string View = "view";
    public const string Booking = "booking";
    public const string Review = "review";
    public const string Assistant = "assistant";
    public const string FeedView = "feed_view";

    public static readonly IReadOnlySet<string> All = new HashSet<string>
    {
        Search, View, Booking, Review, Assistant, FeedView,
    };
}

// Fire-and-forget ingestion: callers must never await DB work on this path. Implementations
// enqueue onto an in-memory channel and a background service batches the actual inserts.
public interface IAnalyticsTracker
{
    void Track(string eventType, string sessionId, Guid? userId = null, Guid? venueId = null, string? metadata = null);
}
