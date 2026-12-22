using Maza.Application.Reviews;
using Maza.Domain.Reviews;
using Maza.Domain.SystemEntities;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace Maza.Infrastructure.Reviews;

public class ReviewRepository : IReviewRepository
{
    private static readonly GeometryFactory Geo = new(new PrecisionModel(), 4326);

    private readonly MazaDbContext _db;

    public ReviewRepository(MazaDbContext db)
    {
        _db = db;
    }

    public Task<bool> VenueExistsPublishedAsync(Guid venueId, CancellationToken ct = default)
        => _db.Venues.AnyAsync(v => v.Id == venueId && v.Status == "published", ct);

    public async Task<bool> IsWithinRadiusAsync(Guid venueId, GeoPoint geo, int radiusMeters, CancellationToken ct = default)
    {
        var point = Geo.CreatePoint(new Coordinate(geo.Lng, geo.Lat));
        return await _db.Venues.AnyAsync(
            v => v.Id == venueId && v.Location != null && v.Location.IsWithinDistance(point, radiusMeters), ct);
    }

    public Task<bool> UserOwnsVenueAsync(Guid userId, Guid venueId, CancellationToken ct = default)
        => _db.Venues.AnyAsync(v => v.Id == venueId && v.OwnerId == userId, ct);

    public Task<bool> HasPublishedReviewAsync(Guid userId, Guid venueId, CancellationToken ct = default)
        => _db.Reviews.AnyAsync(r => r.VenueId == venueId && r.UserId == userId && r.Status == "published", ct);

    public Task<bool> HasRecentVerifiedVisitAsync(Guid userId, Guid venueId, int days, CancellationToken ct = default)
    {
        var since = DateTimeOffset.UtcNow.AddDays(-days);
        return _db.Visits.AnyAsync(v => v.UserId == userId && v.VenueId == venueId && v.Verified && v.VisitedAt >= since, ct);
    }

    public Task<DateTimeOffset?> GetUserCreatedAtAsync(Guid userId, CancellationToken ct = default)
        => _db.Users.Where(u => u.Id == userId).Select(u => (DateTimeOffset?)u.CreatedAt).FirstOrDefaultAsync(ct);

    public Task<int> CountReviewsByUserInWindowAsync(Guid userId, TimeSpan window, CancellationToken ct = default)
    {
        var since = DateTimeOffset.UtcNow - window;
        return _db.Reviews.CountAsync(r => r.UserId == userId && r.CreatedAt >= since, ct);
    }

    public async Task<Guid> CreateReviewAsync(
        Guid venueId, Guid userId, ReviewRatings ratings, string? text, string? purpose, string[] tags,
        GeoPoint? geo, bool visitVerified, decimal antifraudScore, string status, IReadOnlyList<MediaAssetRef> media,
        CancellationToken ct = default)
    {
        var review = new Review
        {
            VenueId = venueId,
            UserId = userId,
            RatingFood = ratings.Food,
            RatingService = ratings.Service,
            RatingAtmosphere = ratings.Atmosphere,
            RatingPrice = ratings.Price,
            RatingCleanliness = ratings.Cleanliness,
            Text = text,
            Purpose = purpose,
            VisitVerified = visitVerified,
            VisitLocation = geo is not null ? Geo.CreatePoint(new Coordinate(geo.Lng, geo.Lat)) : null,
            AntifraudScore = antifraudScore,
            Status = status,
        };

        foreach (var tag in tags.Distinct())
        {
            review.Tags.Add(new ReviewTag { Tag = tag });
        }

        foreach (var m in media)
        {
            review.Media.Add(new ReviewMedia { Type = m.Type, Url = m.Url });
        }

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync(ct);

        if (status == "pending")
        {
            _db.ModerationQueue.Add(new ModerationQueue
            {
                EntityType = "review",
                EntityId = review.Id.ToString(),
                Reason = $"Antifraud score {antifraudScore.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)}",
                Status = "pending",
            });
            await _db.SaveChangesAsync(ct);
        }

        return review.Id;
    }

    public async Task<OwnedReviewInfo?> GetOwnedReviewAsync(Guid reviewId, Guid userId, CancellationToken ct = default)
    {
        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId && r.UserId == userId, ct);
        return review is null ? null : new OwnedReviewInfo(review.Id, review.VenueId, review.UserId, review.CreatedAt);
    }

    public async Task UpdateReviewAsync(Guid reviewId, UpdateReviewRequest request, CancellationToken ct = default)
    {
        var review = await _db.Reviews.Include(r => r.Tags).FirstOrDefaultAsync(r => r.Id == reviewId, ct);
        if (review is null) return;

        if (request.Ratings is not null)
        {
            review.RatingFood = request.Ratings.Food;
            review.RatingService = request.Ratings.Service;
            review.RatingAtmosphere = request.Ratings.Atmosphere;
            review.RatingPrice = request.Ratings.Price;
            review.RatingCleanliness = request.Ratings.Cleanliness;
        }
        if (request.Text is not null)
        {
            review.Text = request.Text;
        }
        if (request.Tags is not null)
        {
            _db.ReviewTags.RemoveRange(review.Tags);
            foreach (var tag in request.Tags.Distinct())
            {
                review.Tags.Add(new ReviewTag { Tag = tag });
            }
        }
        review.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);
    }

    public async Task SoftDeleteReviewAsync(Guid reviewId, CancellationToken ct = default)
    {
        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId, ct);
        if (review is not null)
        {
            review.DeletedAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task<LikeToggleResult> ToggleLikeAsync(Guid reviewId, Guid userId, CancellationToken ct = default)
    {
        var existing = await _db.ReviewLikes.FirstOrDefaultAsync(l => l.ReviewId == reviewId && l.UserId == userId, ct);
        bool liked;
        if (existing is not null)
        {
            _db.ReviewLikes.Remove(existing);
            liked = false;
        }
        else
        {
            _db.ReviewLikes.Add(new ReviewLike { ReviewId = reviewId, UserId = userId });
            liked = true;
        }
        await _db.SaveChangesAsync(ct);

        var likesCount = await _db.ReviewLikes.CountAsync(l => l.ReviewId == reviewId, ct);
        return new LikeToggleResult(likesCount, liked);
    }

    public async Task CreateReportAsync(Guid reviewId, Guid userId, string reason, CancellationToken ct = default)
    {
        _db.ReviewReports.Add(new ReviewReport { ReviewId = reviewId, ReporterId = userId, Reason = reason });
        _db.ModerationQueue.Add(new ModerationQueue
        {
            EntityType = "review",
            EntityId = reviewId.ToString(),
            Reason = $"Reported: {reason}",
            Status = "pending",
        });
        await _db.SaveChangesAsync(ct);
    }

    public Task<bool> UserManagesVenueOfReviewAsync(Guid userId, Guid reviewId, CancellationToken ct = default)
        => _db.Reviews.Where(r => r.Id == reviewId)
            .Join(_db.Venues, r => r.VenueId, v => v.Id, (r, v) => v.OwnerId)
            .AnyAsync(ownerId => ownerId == userId, ct);

    public Task<Guid?> GetReviewVenueIdAsync(Guid reviewId, CancellationToken ct = default)
        => _db.Reviews.Where(r => r.Id == reviewId).Select(r => (Guid?)r.VenueId).FirstOrDefaultAsync(ct);

    public async Task UpsertReplyAsync(Guid reviewId, Guid authorId, string text, CancellationToken ct = default)
    {
        var venueId = await _db.Reviews.Where(r => r.Id == reviewId).Select(r => r.VenueId).FirstAsync(ct);
        var existing = await _db.ReviewReplies.FirstOrDefaultAsync(r => r.ReviewId == reviewId, ct);
        if (existing is not null)
        {
            existing.Text = text;
            existing.CreatedAt = DateTimeOffset.UtcNow;
        }
        else
        {
            _db.ReviewReplies.Add(new ReviewReply { ReviewId = reviewId, VenueId = venueId, AuthorId = authorId, Text = text });
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task<(int TotalCount, IReadOnlyList<MyReviewItemDto> Items)> GetMyReviewsAsync(
        Guid userId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _db.Reviews.AsNoTracking().Where(r => r.UserId == userId);
        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(r => new MyReviewItemDto(
                r.Id, r.VenueId, r.Venue!.Name,
                r.Venue.Media.Where(m => m.IsCover).Select(m => m.Url).FirstOrDefault()
                    ?? r.Venue.Media.OrderBy(m => m.SortOrder).Select(m => m.Url).FirstOrDefault(),
                new ReviewRatings(r.RatingFood, r.RatingService, r.RatingAtmosphere, r.RatingPrice, r.RatingCleanliness),
                r.Text, r.Purpose, r.VisitVerified, r.Status, r.CreatedAt))
            .ToListAsync(ct);

        return (totalCount, items);
    }
}
