namespace Maza.Application.Feed;

public record FeedVideoItemDto(
    string Id,
    string VideoUrl,
    string? ThumbnailUrl,
    Guid VenueId,
    string VenueName,
    string VenueCategoryCode,
    decimal VenueRatingOverall,
    int? VenueAvgCheck,
    bool VenueIsVerified,
    bool VenueOpenNow,
    string SourceType, // "venue" | "review"
    string? ReviewerNickname,
    string? ReviewTextSnippet);

public record FeedPageResult(IReadOnlyList<FeedVideoItemDto> Items, string? NextCursor);
