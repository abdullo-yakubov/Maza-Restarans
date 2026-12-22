using Maza.Application.Manage;

namespace Maza.Api.Contracts.Manage;

/// <summary>status: free|busy|full — see ТЗ section 3.3 "загруженность в реальном времени".</summary>
public record UpdateOccupancyDto(string Status);

/// <summary>role: manager|owner — see ТЗ section 4.7 venue_staff.</summary>
public record AddStaffDto(Guid UserId, string Role);

public record UpdateVenueProfileDto(
    string Name, string? Description, string? Address, double? Lat, double? Lng,
    string? Phone, int? AvgCheck, short? PriceLevel, bool IsHalal, bool HasAlcohol, int? Capacity,
    long CategoryId, long? DistrictId, long[] CuisineIds, long[] FeatureIds, string Status)
{
    public UpdateVenueProfileRequest ToDomain() => new(
        Name, Description, Address, Lat, Lng, Phone, AvgCheck, PriceLevel, IsHalal, HasAlcohol,
        Capacity, CategoryId, DistrictId, CuisineIds, FeatureIds, Status);
}

public record MenuItemDto(Guid? Id, string Name, string? Description, int Price, long? DishId, string? PhotoUrl, bool IsAvailable, bool IsHalal);
public record MenuCategoryDto(long? Id, string NameRu, string NameTj, string NameEn, int SortOrder, MenuItemDto[] Items);
public record UpsertMenuDto(MenuCategoryDto[] Categories);

public record HoursDto(short Weekday, string OpenTime, string CloseTime, bool IsRamadan);
public record UpsertHoursDto(HoursDto[] Hours);

public record VacancyRequestDto(string Position, string? Description, string? Salary, string? Contact, string? Status);
public record ReplyDto(string Text);
public record CampaignRequestDto(string Type, decimal Budget, DateTimeOffset StartsAt, DateTimeOffset? EndsAt)
{
    public CreateCampaignRequest ToDomain() => new(Type, Budget, StartsAt, EndsAt);
}

public record UpdateBookingStatusDto(string Status);
public record CreateAvailabilityBlockDto(DateOnly BlockedDate, string? FromTime, string? ToTime, string? Reason)
{
    public Maza.Application.Manage.CreateAvailabilityBlockRequest ToDomain() => new(BlockedDate, FromTime, ToTime, Reason);
}

public record PromotionRequestDto(
    string TitleRu, string TitleTj, string TitleEn, string? Description,
    int? DiscountPercent, DateTimeOffset StartsAt, DateTimeOffset? EndsAt, bool IsActive)
{
    public UpsertPromotionRequest ToDomain() => new(TitleRu, TitleTj, TitleEn, Description, DiscountPercent, StartsAt, EndsAt, IsActive);
}
