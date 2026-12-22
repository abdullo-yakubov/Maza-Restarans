using Maza.Application.Feed;
using Maza.Infrastructure.Persistence;
using Maza.Infrastructure.Venues;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Feed;

public class FeedRepository : IFeedRepository
{
    private readonly MazaDbContext _db;

    public FeedRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<FeedPageResult> GetVideoFeedAsync(string? cursor, int pageSize, CancellationToken ct = default)
    {
        var skip = 0;
        if (!string.IsNullOrEmpty(cursor) && int.TryParse(cursor, out var parsedSkip) && parsedSkip > 0)
        {
            skip = parsedSkip;
        }

        var (weekday, time) = OpenNowCalculator.NowInDushanbe();

        // Source 1: venue_media rows of type "video", joined to their venue for display info.
        var venueVideos = _db.VenueMedia.AsNoTracking()
            .Where(m => m.Type == "video" && m.Venue!.Status == "published")
            .Select(m => new
            {
                Id = "venue-media-" + m.Id,
                VideoUrl = m.Url,
                ThumbnailUrl = m.Venue!.Media.Where(x => x.IsCover).Select(x => x.Url).FirstOrDefault()
                    ?? m.Venue.Media.OrderBy(x => x.SortOrder).Select(x => x.Url).FirstOrDefault(),
                VenueId = m.Venue.Id,
                VenueName = m.Venue.Name,
                VenueCategoryCode = m.Venue.Category!.Code,
                VenueRatingOverall = m.Venue.RatingOverall,
                VenueAvgCheck = m.Venue.AvgCheck,
                VenueIsVerified = m.Venue.IsVerified,
                VenueOpenNow = m.Venue.Hours.Any(h => h.Weekday == weekday && h.OpenTime <= time && time < h.CloseTime),
                SourceType = "venue",
                ReviewerNickname = (string?)null,
                ReviewTextSnippet = (string?)null,
                SortRating = m.Venue.RatingOverall,
                SortCreatedAt = m.Venue.CreatedAt,
            });

        // Source 2: review_media rows of type "video" whose parent review is published.
        var reviewVideos = _db.ReviewMedia.AsNoTracking()
            .Where(m => m.Type == "video" && m.Review!.Status == "published" && m.Review.Venue!.Status == "published")
            .Select(m => new
            {
                Id = "review-media-" + m.Id,
                VideoUrl = m.Url,
                ThumbnailUrl = m.Review!.Venue!.Media.Where(x => x.IsCover).Select(x => x.Url).FirstOrDefault()
                    ?? m.Review.Venue.Media.OrderBy(x => x.SortOrder).Select(x => x.Url).FirstOrDefault(),
                VenueId = m.Review.Venue.Id,
                VenueName = m.Review.Venue.Name,
                VenueCategoryCode = m.Review.Venue.Category!.Code,
                VenueRatingOverall = m.Review.Venue.RatingOverall,
                VenueAvgCheck = m.Review.Venue.AvgCheck,
                VenueIsVerified = m.Review.Venue.IsVerified,
                VenueOpenNow = m.Review.Venue.Hours.Any(h => h.Weekday == weekday && h.OpenTime <= time && time < h.CloseTime),
                SourceType = "review",
                ReviewerNickname = (string?)m.Review.User!.Nickname,
                ReviewTextSnippet = m.Review.Text != null && m.Review.Text.Length > 140 ? m.Review.Text.Substring(0, 140) : m.Review.Text,
                SortRating = m.Review.Venue.RatingOverall,
                SortCreatedAt = m.Review.CreatedAt,
            });

        // Each source is queried, ordered, and materialized separately (EF Core cannot translate
        // a LINQ Concat/Union across two differently-shaped anonymous projections into one SQL
        // statement reliably here), then merged and re-sorted in memory. This keeps each query
        // EF-Core-idiomatic at the cost of fetching `skip + pageSize` rows from each source.
        var take = skip + pageSize;

        var venueRows = await venueVideos
            .OrderByDescending(v => v.SortRating)
            .ThenByDescending(v => v.SortCreatedAt)
            .Take(take)
            .ToListAsync(ct);

        var reviewRows = await reviewVideos
            .OrderByDescending(v => v.SortRating)
            .ThenByDescending(v => v.SortCreatedAt)
            .Take(take)
            .ToListAsync(ct);

        var merged = venueRows
            .Select(v => new FeedVideoItemDto(
                v.Id, v.VideoUrl, v.ThumbnailUrl, v.VenueId, v.VenueName, v.VenueCategoryCode,
                v.VenueRatingOverall, v.VenueAvgCheck, v.VenueIsVerified, v.VenueOpenNow,
                v.SourceType, v.ReviewerNickname, v.ReviewTextSnippet))
            .Concat(reviewRows.Select(v => new FeedVideoItemDto(
                v.Id, v.VideoUrl, v.ThumbnailUrl, v.VenueId, v.VenueName, v.VenueCategoryCode,
                v.VenueRatingOverall, v.VenueAvgCheck, v.VenueIsVerified, v.VenueOpenNow,
                v.SourceType, v.ReviewerNickname, v.ReviewTextSnippet)))
            .OrderByDescending(v => v.VenueRatingOverall)
            .ToList();

        var page = merged.Skip(skip).Take(pageSize).ToList();
        var nextSkip = skip + page.Count;
        var hasMore = merged.Count > nextSkip || venueRows.Count == take || reviewRows.Count == take;
        var nextCursor = page.Count > 0 && hasMore ? nextSkip.ToString() : null;

        return new FeedPageResult(page, nextCursor);
    }
}
