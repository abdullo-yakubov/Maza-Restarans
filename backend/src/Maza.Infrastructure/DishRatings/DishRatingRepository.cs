using Maza.Application.DishRatings;
using Maza.Domain.Catalog;
using Maza.Domain.Gamification;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.DishRatings;

public class DishRatingRepository : IDishRatingRepository
{
    private readonly MazaDbContext _db;

    public DishRatingRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<DishRatingDto> RateAsync(Guid userId, Guid venueId, long dishId, short rating, CancellationToken ct = default)
    {
        var existing = await _db.DishRatings
            .FirstOrDefaultAsync(r => r.UserId == userId && r.VenueId == venueId && r.DishId == dishId, ct);

        if (existing is null)
        {
            _db.DishRatings.Add(new DishRating { UserId = userId, VenueId = venueId, DishId = dishId, Rating = rating });
        }
        else
        {
            existing.Rating = rating;
        }

        var alreadyUnlocked = await _db.GastroPassportEntries
            .AnyAsync(g => g.UserId == userId && g.DishId == dishId, ct);
        if (!alreadyUnlocked)
        {
            _db.GastroPassportEntries.Add(new GastroPassportEntry { UserId = userId, DishId = dishId });
        }

        await _db.SaveChangesAsync(ct);

        return await GetDishRatingAsync(venueId, dishId, userId, ct);
    }

    public async Task<IReadOnlyList<DishRatingDto>> GetForVenueAsync(Guid venueId, Guid? currentUserId, CancellationToken ct = default)
    {
        var dishIds = await _db.DishRatings
            .Where(r => r.VenueId == venueId)
            .Select(r => r.DishId)
            .Distinct()
            .ToListAsync(ct);

        var result = new List<DishRatingDto>();
        foreach (var dishId in dishIds)
        {
            result.Add(await GetDishRatingAsync(venueId, dishId, currentUserId, ct));
        }
        return result;
    }

    private async Task<DishRatingDto> GetDishRatingAsync(Guid venueId, long dishId, Guid? currentUserId, CancellationToken ct)
    {
        var dish = await _db.Dishes.FirstAsync(d => d.Id == dishId, ct);
        var ratings = await _db.DishRatings.Where(r => r.VenueId == venueId && r.DishId == dishId).ToListAsync(ct);
        var myRating = currentUserId is null
            ? (short?)null
            : ratings.FirstOrDefault(r => r.UserId == currentUserId)?.Rating;

        return new DishRatingDto(
            dish.Id, dish.Code, dish.NameRu, dish.NameTj, dish.NameEn,
            ratings.Count == 0 ? 0 : Math.Round(ratings.Average(r => r.Rating), 2),
            ratings.Count,
            myRating);
    }
}
