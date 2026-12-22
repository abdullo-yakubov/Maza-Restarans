namespace Maza.Application.Admin;

public record PagedResult<T>(int TotalCount, int Page, int PageSize, IReadOnlyList<T> Items);

public record AdminUserDto(Guid Id, string Phone, string Nickname, short Level, bool IsExpert, string Status, string[] Roles, DateTimeOffset CreatedAt);
public record UpdateUserRequest(string[]? Roles, string? Status);

public record AdminVenueDto(Guid Id, string Name, string CategoryCode, string Status, bool IsVerified, Guid? OwnerId, DateTimeOffset CreatedAt);
public record UpdateVenueRequest(string? Name, string? Description, string? Status);

public record AdminReviewDto(Guid Id, Guid VenueId, string VenueName, Guid UserId, string UserNickname, string? Text,
    short RatingFood, short RatingService, short RatingAtmosphere, short RatingPrice, short RatingCleanliness,
    string Status, DateTimeOffset CreatedAt);
public record UpdateReviewStatusRequest(string Status);

public record ModerationItemDto(long Id, string EntityType, string EntityId, string? Reason, string Status, DateTimeOffset CreatedAt);
public record ModerationDecisionRequest(bool Approve, string? Reason);

public record ReportDto(long Id, Guid ReviewId, Guid ReporterId, string Reason, string Status, DateTimeOffset CreatedAt);

public record DictionaryItemDto(long Id, string? Code, string NameRu, string NameTj, string NameEn, string? Extra);
public record UpsertDictionaryItemRequest(string? Code, string NameRu, string NameTj, string NameEn, string? Extra);

public record CollectionDto(long Id, string NameRu, string NameTj, string NameEn, string Type, bool IsPublished, Guid[] VenueIds);
public record UpsertCollectionRequest(string NameRu, string NameTj, string NameEn, string Type, bool IsPublished);

public record BannerDto(long Id, string ImageUrl, string? Link, string Placement, bool IsActive, DateTimeOffset? StartsAt, DateTimeOffset? EndsAt);
public record UpsertBannerRequest(string ImageUrl, string? Link, string Placement, bool IsActive, DateTimeOffset? StartsAt, DateTimeOffset? EndsAt);

public record StatsOverviewDto(
    int TotalUsers, int ActiveUsers, int NewUsersInPeriod,
    int TotalVenues, int PublishedVenues, int VerifiedVenues,
    int TotalReviews, int PendingReviews,
    TopVenueDto[] TopByViews, TopVenueDto[] TopByRating);

public record TopVenueDto(Guid Id, string Name, decimal RatingOverall, int Views);

public record AdminSubscriptionDto(long Id, Guid VenueId, string VenueName, string Plan, string Status, DateTimeOffset StartedAt, DateTimeOffset? ExpiresAt);
public record UpdateSubscriptionRequest(string Plan, string Status, DateTimeOffset? ExpiresAt);

public record AdminCampaignDto(long Id, Guid VenueId, string VenueName, string Type, string Status, decimal Budget, DateTimeOffset StartsAt, DateTimeOffset? EndsAt, long Impressions, long Clicks);
public record UpdateCampaignStatusRequest(string Status);

public record ExpertVerificationDto(long Id, Guid UserId, string UserNickname, string Status, string? Comment, string? DocumentsUrl, DateTimeOffset CreatedAt, DateTimeOffset? ReviewedAt);
public record DecideExpertVerificationRequest(bool Approve, string? Comment);

public record TranslationDto(long Id, string EntityType, string EntityId, string Field, string Locale, string Value);
public record UpsertTranslationRequest(string EntityType, string EntityId, string Field, string Locale, string Value);

public record FeatureFlagDto(long Id, string Key, bool IsEnabled, string? Description);
public record UpsertFeatureFlagRequest(string Key, bool IsEnabled, string? Description);

public record AuditLogEntryDto(long Id, Guid? ActorId, string? ActorNickname, string Action, string EntityType, string EntityId, string? Diff, string? Ip, DateTimeOffset CreatedAt);
