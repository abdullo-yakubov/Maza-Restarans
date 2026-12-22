namespace Maza.Application.Reviews;

public record OwnedReviewInfo(Guid Id, Guid VenueId, Guid UserId, DateTimeOffset CreatedAt);

public interface IReviewRepository
{
    Task<bool> VenueExistsPublishedAsync(Guid venueId, CancellationToken ct = default);
    Task<bool> IsWithinRadiusAsync(Guid venueId, GeoPoint geo, int radiusMeters, CancellationToken ct = default);
    Task<bool> UserOwnsVenueAsync(Guid userId, Guid venueId, CancellationToken ct = default);
    Task<bool> HasPublishedReviewAsync(Guid userId, Guid venueId, CancellationToken ct = default);
    Task<bool> HasRecentVerifiedVisitAsync(Guid userId, Guid venueId, int days, CancellationToken ct = default);
    Task<DateTimeOffset?> GetUserCreatedAtAsync(Guid userId, CancellationToken ct = default);
    Task<int> CountReviewsByUserInWindowAsync(Guid userId, TimeSpan window, CancellationToken ct = default);

    Task<Guid> CreateReviewAsync(
        Guid venueId, Guid userId, ReviewRatings ratings, string? text, string? purpose, string[] tags,
        GeoPoint? geo, bool visitVerified, decimal antifraudScore, string status, IReadOnlyList<MediaAssetRef> media,
        CancellationToken ct = default);

    Task<OwnedReviewInfo?> GetOwnedReviewAsync(Guid reviewId, Guid userId, CancellationToken ct = default);
    Task UpdateReviewAsync(Guid reviewId, UpdateReviewRequest request, CancellationToken ct = default);
    Task SoftDeleteReviewAsync(Guid reviewId, CancellationToken ct = default);

    Task<LikeToggleResult> ToggleLikeAsync(Guid reviewId, Guid userId, CancellationToken ct = default);
    Task CreateReportAsync(Guid reviewId, Guid userId, string reason, CancellationToken ct = default);
    Task<bool> UserManagesVenueOfReviewAsync(Guid userId, Guid reviewId, CancellationToken ct = default);
    Task<Guid?> GetReviewVenueIdAsync(Guid reviewId, CancellationToken ct = default);
    Task UpsertReplyAsync(Guid reviewId, Guid authorId, string text, CancellationToken ct = default);

    Task<(int TotalCount, IReadOnlyList<MyReviewItemDto> Items)> GetMyReviewsAsync(
        Guid userId, int page, int pageSize, CancellationToken ct = default);
}
