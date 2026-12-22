namespace Maza.Application.Manage;

public record ManageVenueListItemDto(Guid Id, string Name, string CategoryCode, string Status, bool IsVerified);

public record ManageVenueDetailDto(
    Guid Id, string Name, string? Description, string? Address, double? Lat, double? Lng,
    string? Phone, int? AvgCheck, short? PriceLevel, bool IsHalal, bool HasAlcohol, int? Capacity,
    long CategoryId, long? DistrictId, string Status, bool IsVerified, long[] CuisineIds, long[] FeatureIds);

public record UpdateVenueProfileRequest(
    string Name, string? Description, string? Address, double? Lat, double? Lng,
    string? Phone, int? AvgCheck, short? PriceLevel, bool IsHalal, bool HasAlcohol, int? Capacity,
    long CategoryId, long? DistrictId, long[] CuisineIds, long[] FeatureIds, string Status);

public record MenuItemUpsert(Guid? Id, string Name, string? Description, int Price, long? DishId, string? PhotoUrl, bool IsAvailable, bool IsHalal);
public record MenuCategoryUpsert(long? Id, string NameRu, string NameTj, string NameEn, int SortOrder, MenuItemUpsert[] Items);

public record HoursUpsert(short Weekday, string OpenTime, string CloseTime, bool IsRamadan);

public record VacancyDto(long Id, string Position, string? Description, string? Salary, string? Contact, string Status, DateTimeOffset CreatedAt);
public record UpsertVacancyRequest(string Position, string? Description, string? Salary, string? Contact, string? Status);

public record ManageMediaDto(long Id, string Type, string Url, bool IsCover, int SortOrder);

public record VenueStaffDto(long Id, Guid UserId, string Nickname, string Phone, string Role);

public record SubscriptionDto(string Plan, string Status, DateTimeOffset StartedAt, DateTimeOffset? ExpiresAt);
public record CampaignDto(long Id, string Type, string Status, decimal Budget, DateTimeOffset StartsAt, DateTimeOffset? EndsAt, long Impressions, long Clicks, DateTimeOffset CreatedAt);
public record CreateCampaignRequest(string Type, decimal Budget, DateTimeOffset StartsAt, DateTimeOffset? EndsAt);

public record StatsDayPoint(DateOnly Date, int Views, int Calls, int Routes, int Clicks, int Bookings);
public record StatsSummaryDto(int TotalViews, int TotalCalls, int TotalRoutes, int TotalClicks, int TotalBookings, decimal ConversionRate, StatsDayPoint[] Series);

public record ManageReviewDto(
    Guid Id, string UserNickname, short RatingFood, short RatingService, short RatingAtmosphere,
    short RatingPrice, short RatingCleanliness, string? Text, string Status, bool VisitVerified,
    DateTimeOffset CreatedAt, string? ReplyText);

public record ManageBookingDto(
    Guid Id, string UserNickname, DateOnly Date, TimeOnly Time, int Guests, string Status,
    int? PrepaymentAmount, string? PaymentStatus, string? Note, DateTimeOffset CreatedAt);

public record AvailabilityBlockDto(long Id, DateOnly BlockedDate, string? FromTime, string? ToTime, string? Reason);
public record CreateAvailabilityBlockRequest(DateOnly BlockedDate, string? FromTime, string? ToTime, string? Reason);

public record ManageBanquetRequestDto(
    Guid Id, string UserNickname, string Occasion, int Guests, DateOnly EventDate, int? Budget,
    string[] Needs, string Status, DateTimeOffset CreatedAt);

public record ManagePromotionDto(
    long Id, string TitleRu, string TitleTj, string TitleEn, string? Description,
    int? DiscountPercent, DateTimeOffset StartsAt, DateTimeOffset? EndsAt, bool IsPaid, bool IsActive);
public record UpsertPromotionRequest(
    string TitleRu, string TitleTj, string TitleEn, string? Description,
    int? DiscountPercent, DateTimeOffset StartsAt, DateTimeOffset? EndsAt, bool IsActive);
