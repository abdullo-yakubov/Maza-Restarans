using Maza.Application.Venues;

namespace Maza.Application.Favorites;

public interface IFavoriteRepository
{
    Task<bool> ToggleAsync(Guid userId, Guid venueId, CancellationToken ct = default);
    Task<PagedResult<VenueListItemDto>> GetMyFavoritesAsync(Guid userId, int page, int pageSize, CancellationToken ct = default);
}
