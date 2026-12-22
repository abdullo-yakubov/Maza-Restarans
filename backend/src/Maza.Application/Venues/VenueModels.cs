namespace Maza.Application.Venues;

public enum VenueSort { Popularity, PriceAsc, PriceDesc, New, Distance, Rating }
public enum ReviewSort { Helpful, New }

// Several `features` values mean the venue must have ALL of them (AND).
// Several `cuisine` values mean the venue must have ANY of them (OR).
public record VenueListFilter(
    string? Q,
    string? Category,
    string[] Cuisines,
    short? PriceLevel,
    int? MinPrice,
    int? MaxPrice,
    decimal? RatingMin,
    double? Lat,
    double? Lng,
    double? RadiusMeters,
    long? DistrictId,
    string? Purpose,
    string[] Features,
    string? Dish,
    bool? Halal,
    bool? HasAlcohol,
    bool? OpenNow,
    bool? IsRamadanMenu,
    VenueSort Sort,
    int Page,
    int PageSize);

public record VenueMapFilter(
    double MinLat,
    double MinLng,
    double MaxLat,
    double MaxLng,
    string? Category,
    string[] Cuisines,
    short? PriceLevel,
    decimal? RatingMin,
    string? Purpose,
    string[] Features,
    string? Dish,
    bool? Halal,
    bool? HasAlcohol,
    bool? OpenNow,
    bool? IsRamadanMenu);

public record PagedResult<T>(int TotalCount, int Page, int PageSize, IReadOnlyList<T> Items);

public record VenueListItemDto(
    Guid Id, string Name, string CategoryCode, short? PriceLevel, int? AvgCheck,
    decimal RatingOverall, int ReviewsCount, double? DistanceMeters, bool IsHalal,
    bool IsVerified, string? CoverUrl, bool OpenNow, string[] CuisineCodes, string[] FeatureCodes,
    string? OccupancyStatus, bool IsSecretGuestVerified);

public record RatingBreakdownDto(decimal Food, decimal Service, decimal Atmosphere, decimal Price, decimal Cleanliness);
public record VenueMediaDto(long Id, string Type, string Url, bool IsCover, int SortOrder);
public record VenueHoursDto(short Weekday, string OpenTime, string CloseTime, bool IsRamadan);
public record FeatureDto(string Code, string NameRu, string NameTj, string NameEn, string? Icon);
public record CuisineDto(string Code, string NameRu, string NameTj, string NameEn);

public record VenueDetailDto(
    Guid Id, string Name, string CategoryCode, string? Description, string? Address,
    double? Lat, double? Lng, int? AvgCheck, short? PriceLevel, string? Phone,
    bool IsHalal, bool HasAlcohol, bool IsVerified, int? Capacity,
    decimal? PricesMatchMenuScore, decimal? PortionsMatchPhotoScore,
    decimal RatingOverall, int ReviewsCount, RatingBreakdownDto Ratings,
    VenueMediaDto[] Media, VenueHoursDto[] Hours, bool OpenNow,
    FeatureDto[] Features, CuisineDto[] Cuisines,
    string? OccupancyStatus, bool IsSecretGuestVerified);

public record MenuItemDto(Guid Id, string Name, string? Description, int Price, string? PhotoUrl, string? DishCode, bool IsHalal);
public record MenuCategoryDto(long CategoryId, string NameRu, string NameTj, string NameEn, MenuItemDto[] Items);

public record ReviewUserDto(string Nickname, string? AvatarUrl, bool IsExpert);
public record ReviewReplyDto(string Text, DateTimeOffset CreatedAt);
public record ReviewListItemDto(
    Guid Id, ReviewUserDto User, RatingBreakdownDto Ratings, string? Text, string[] Tags,
    string? Purpose, string[] MediaUrls, int LikesCount, bool LikedByMe, bool VisitVerified,
    DateTimeOffset CreatedAt, ReviewReplyDto? Reply);

public record MapPointDto(Guid Id, string Name, double Lat, double Lng, string CategoryCode, short? PriceLevel, decimal RatingOverall, bool IsVerified);
