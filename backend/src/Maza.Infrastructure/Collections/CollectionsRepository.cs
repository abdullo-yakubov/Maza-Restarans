using Maza.Application.Collections;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Collections;

public class CollectionsRepository : ICollectionsRepository
{
    private readonly MazaDbContext _db;

    public CollectionsRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CollectionSummaryDto>> GetPublishedAsync(CancellationToken ct = default)
        => await _db.Collections.AsNoTracking().Where(c => c.IsPublished)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CollectionSummaryDto(c.Id, c.NameRu, c.NameTj, c.NameEn, c.Type))
            .ToListAsync(ct);

    public async Task<CollectionDetailDto?> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var collection = await _db.Collections.AsNoTracking()
            .Where(c => c.Id == id && c.IsPublished)
            .Select(c => new
            {
                c.Id, c.NameRu, c.NameTj, c.NameEn, c.Type,
                Venues = c.Items.OrderBy(i => i.SortOrder).Select(i => new CollectionVenueDto(
                    i.Venue!.Id, i.Venue.Name, i.Venue.Category!.Code, i.Venue.RatingOverall, i.Venue.ReviewsCount,
                    i.Venue.Media.Where(m => m.IsCover).Select(m => m.Url).FirstOrDefault()
                        ?? i.Venue.Media.OrderBy(m => m.SortOrder).Select(m => m.Url).FirstOrDefault())).ToArray(),
            })
            .FirstOrDefaultAsync(ct);

        return collection is null
            ? null
            : new CollectionDetailDto(collection.Id, collection.NameRu, collection.NameTj, collection.NameEn, collection.Type, collection.Venues);
    }
}
