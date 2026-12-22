using Maza.Application.Favorites;
using Maza.Application.Venues;
using Maza.Domain.UserActions;
using Maza.Infrastructure.Persistence;
using Maza.Infrastructure.Venues;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Favorites;

public class FavoriteRepository : IFavoriteRepository
{
    private readonly MazaDbContext _db;

    public FavoriteRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<bool> ToggleAsync(Guid userId, Guid venueId, CancellationToken ct = default)
    {
        var existing = await _db.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.VenueId == venueId, ct);
        bool favorited;
        if (existing is not null)
        {
            _db.Favorites.Remove(existing);
            favorited = false;
        }
        else
        {
            _db.Favorites.Add(new Favorite { UserId = userId, VenueId = venueId });
            favorited = true;
        }
        await _db.SaveChangesAsync(ct);
        return favorited;
    }

    public async Task<PagedResult<VenueListItemDto>> GetMyFavoritesAsync(Guid userId, int page, int pageSize, CancellationToken ct = default)
    {
        var (weekday, time) = OpenNowCalculator.NowInDushanbe();

        var query = _db.Favorites.Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => f.Venue!);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new VenueListItemDto(
                v.Id, v.Name, v.Category!.Code, v.PriceLevel, v.AvgCheck, v.RatingOverall, v.ReviewsCount,
                null, v.IsHalal, v.IsVerified,
                v.Media.Where(m => m.IsCover).Select(m => m.Url).FirstOrDefault() ?? v.Media.OrderBy(m => m.SortOrder).Select(m => m.Url).FirstOrDefault(),
                v.Hours.Any(h => h.Weekday == weekday && h.OpenTime <= time && time < h.CloseTime),
                v.VenueCuisines.Select(vc => vc.Cuisine!.Code).ToArray(),
                v.VenueFeatures.Select(vf => vf.Feature!.Code).ToArray(),
                v.OccupancyStatus, v.SecretGuestVerifiedAt != null))
            .ToListAsync(ct);

        return new PagedResult<VenueListItemDto>(totalCount, page, pageSize, items);
    }
}
