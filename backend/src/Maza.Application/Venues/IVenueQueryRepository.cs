namespace Maza.Application.Venues;

public record PriceHistoryPointDto(DateOnly Date, int AvgCheck);

public interface IVenueQueryRepository
{
    Task<PagedResult<VenueListItemDto>> GetVenuesAsync(VenueListFilter filter, CancellationToken ct = default);
    Task<VenueDetailDto?> GetVenueDetailAsync(Guid id, CancellationToken ct = default);
    Task<MenuCategoryDto[]?> GetVenueMenuAsync(Guid id, CancellationToken ct = default);
    Task<PagedResult<ReviewListItemDto>?> GetVenueReviewsAsync(Guid id, ReviewSort sort, int page, int pageSize, Guid? currentUserId = null, CancellationToken ct = default);
    Task<(MapPointDto[] Points, int Total)> GetMapPointsAsync(VenueMapFilter filter, CancellationToken ct = default);
    Task<int?> GetCurrentAvgCheckAsync(Guid id, CancellationToken ct = default);
    Task<PriceHistoryPointDto[]?> GetPriceHistoryAsync(Guid id, CancellationToken ct = default);
}
