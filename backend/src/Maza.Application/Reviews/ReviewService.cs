using Maza.Application.Common;
using Maza.Application.Loyalty;
using Maza.Application.Media;
using Microsoft.Extensions.Options;

namespace Maza.Application.Reviews;

public class ReviewService
{
    private readonly IReviewRepository _repository;
    private readonly IMediaAssetRepository _mediaRepository;
    private readonly IRatingRecalcQueue _ratingQueue;
    private readonly LoyaltyService _loyaltyService;
    private readonly ReviewOptions _options;

    public ReviewService(
        IReviewRepository repository,
        IMediaAssetRepository mediaRepository,
        IRatingRecalcQueue ratingQueue,
        LoyaltyService loyaltyService,
        IOptions<ReviewOptions> options)
    {
        _repository = repository;
        _mediaRepository = mediaRepository;
        _ratingQueue = ratingQueue;
        _loyaltyService = loyaltyService;
        _options = options.Value;
    }

    public async Task<ReviewCreatedDto> CreateReviewAsync(Guid venueId, Guid userId, CreateReviewRequest request, CancellationToken ct = default)
    {
        if (!await _repository.VenueExistsPublishedAsync(venueId, ct))
        {
            throw new ReviewException(ReviewErrorCode.VenueNotFound, "Venue not found or not published.");
        }

        if (await _repository.UserOwnsVenueAsync(userId, venueId, ct))
        {
            throw new ReviewException(ReviewErrorCode.ManagerCannotReview, "Venue managers cannot review their own venue.");
        }

        if (await _repository.HasPublishedReviewAsync(userId, venueId, ct))
        {
            throw new ReviewException(ReviewErrorCode.AlreadyReviewed, "You have already reviewed this venue. Edit your existing review instead.");
        }

        var geoVerified = request.Geo is not null
            && await _repository.IsWithinRadiusAsync(venueId, request.Geo, _options.GeoVerificationRadiusMeters, ct);

        var visitVerified = geoVerified
            || await _repository.HasRecentVerifiedVisitAsync(userId, venueId, _options.RecentVisitWindowDays, ct);

        var antifraudScore = await ComputeAntifraudScoreAsync(userId, visitVerified, request.Text, ct);
        var status = antifraudScore >= _options.AntifraudPendingThreshold ? "pending" : "published";

        var media = new List<MediaAssetRef>();
        if (request.MediaIds.Length > 0)
        {
            var assets = await _mediaRepository.GetUnconsumedOwnedAsync(request.MediaIds, userId, ct);
            if (assets.Count != request.MediaIds.Length)
            {
                throw new ReviewException(ReviewErrorCode.InvalidMedia, "One or more media items are invalid, already used, or not owned by you.");
            }
            media.AddRange(assets.Select(a => new MediaAssetRef(a.Id, a.Type, a.Url)));
        }

        var reviewId = await _repository.CreateReviewAsync(
            venueId, userId, request.Ratings, request.Text, request.Purpose, request.Tags,
            request.Geo, visitVerified, antifraudScore, status, media, ct);

        if (media.Count > 0)
        {
            await _mediaRepository.MarkConsumedAsync(media.Select(m => m.Id), ct);
        }

        _ratingQueue.Enqueue(venueId);

        if (status == "published")
        {
            await _loyaltyService.AwardForPublishedReviewAsync(userId, reviewId, ct);
        }

        return new ReviewCreatedDto(reviewId, visitVerified, status, DateTimeOffset.UtcNow);
    }

    public async Task UpdateReviewAsync(Guid reviewId, Guid userId, UpdateReviewRequest request, CancellationToken ct = default)
    {
        var owned = await _repository.GetOwnedReviewAsync(reviewId, userId, ct)
            ?? throw new ReviewException(ReviewErrorCode.NotFound, "Review not found.");

        if (DateTimeOffset.UtcNow - owned.CreatedAt > TimeSpan.FromDays(_options.EditWindowDays))
        {
            throw new ReviewException(ReviewErrorCode.EditWindowExpired, $"Reviews can only be edited within {_options.EditWindowDays} days.");
        }

        await _repository.UpdateReviewAsync(reviewId, request, ct);
        _ratingQueue.Enqueue(owned.VenueId);
    }

    public async Task DeleteReviewAsync(Guid reviewId, Guid userId, CancellationToken ct = default)
    {
        var owned = await _repository.GetOwnedReviewAsync(reviewId, userId, ct)
            ?? throw new ReviewException(ReviewErrorCode.NotFound, "Review not found.");

        await _repository.SoftDeleteReviewAsync(reviewId, ct);
        _ratingQueue.Enqueue(owned.VenueId);
    }

    public Task<LikeToggleResult> ToggleLikeAsync(Guid reviewId, Guid userId, CancellationToken ct = default)
        => _repository.ToggleLikeAsync(reviewId, userId, ct);

    public Task ReportReviewAsync(Guid reviewId, Guid userId, string reason, CancellationToken ct = default)
        => _repository.CreateReportAsync(reviewId, userId, reason, ct);

    public async Task ReplyToReviewAsync(Guid reviewId, Guid managerUserId, string text, CancellationToken ct = default)
    {
        if (!await _repository.UserManagesVenueOfReviewAsync(managerUserId, reviewId, ct))
        {
            throw new ReviewException(ReviewErrorCode.Forbidden, "You can only reply to reviews of venues you manage.");
        }

        await _repository.UpsertReplyAsync(reviewId, managerUserId, text, ct);
    }

    private async Task<decimal> ComputeAntifraudScoreAsync(Guid userId, bool visitVerified, string? text, CancellationToken ct)
    {
        decimal score = 0;

        if (!visitVerified)
        {
            score += 0.3m;
        }

        var createdAt = await _repository.GetUserCreatedAtAsync(userId, ct);
        if (createdAt is not null && DateTimeOffset.UtcNow - createdAt < TimeSpan.FromDays(3))
        {
            score += 0.3m;
        }

        var recentCount = await _repository.CountReviewsByUserInWindowAsync(userId, TimeSpan.FromMinutes(10), ct);
        if (recentCount >= 1)
        {
            score += 0.2m;
        }

        if (string.IsNullOrWhiteSpace(text) || text.Trim().Length < 5)
        {
            score += 0.1m;
        }

        return Math.Min(score, 1.0m);
    }

    public Task<(int TotalCount, IReadOnlyList<MyReviewItemDto> Items)> GetMyReviewsAsync(
        Guid userId, int page, int pageSize, CancellationToken ct = default)
        => _repository.GetMyReviewsAsync(userId, page, pageSize, ct);
}
