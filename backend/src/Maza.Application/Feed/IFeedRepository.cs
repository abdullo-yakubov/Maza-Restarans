namespace Maza.Application.Feed;

public interface IFeedRepository
{
    /// <summary>
    /// Returns a page of vertical video feed items sourced from venue_media and review_media
    /// (type == "video"), ordered by a mix of venue rating and recency.
    /// Pagination uses an opaque numeric-offset cursor (stringified skip count) because neither
    /// VenueMedia nor ReviewMedia carries a CreatedAt column to build a true keyset cursor on.
    /// </summary>
    Task<FeedPageResult> GetVideoFeedAsync(string? cursor, int pageSize, CancellationToken ct = default);
}
