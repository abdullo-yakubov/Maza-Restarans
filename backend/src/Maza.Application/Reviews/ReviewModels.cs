namespace Maza.Application.Reviews;

public record ReviewRatings(short Food, short Service, short Atmosphere, short Price, short Cleanliness);
public record GeoPoint(double Lat, double Lng);

public record CreateReviewRequest(
    ReviewRatings Ratings, string? Text, string? Purpose, string[] Tags, GeoPoint? Geo, Guid[] MediaIds);

public record UpdateReviewRequest(ReviewRatings? Ratings, string? Text, string[]? Tags);

public record ReviewCreatedDto(Guid Id, bool VisitVerified, string Status, DateTimeOffset CreatedAt);

public record LikeToggleResult(int LikesCount, bool Liked);

public record MediaAssetRef(Guid Id, string Type, string Url);

public record MyReviewItemDto(
    Guid Id, Guid VenueId, string VenueName, string? VenueCoverUrl,
    ReviewRatings Ratings, string? Text, string? Purpose, bool VisitVerified, string Status, DateTimeOffset CreatedAt);
