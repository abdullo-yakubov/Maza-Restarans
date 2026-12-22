using Maza.Application.Geo;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Geo;

public class GeoDictionaryRepository : IGeoDictionaryRepository
{
    private readonly MazaDbContext _db;

    public GeoDictionaryRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CityDto>> GetCitiesAsync(CancellationToken ct = default)
        => await _db.Cities.AsNoTracking()
            .OrderBy(c => c.NameRu)
            .Select(c => new CityDto(c.Id, c.NameRu, c.NameTj, c.NameEn))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<DistrictDto>> GetDistrictsAsync(long? cityId, CancellationToken ct = default)
        => await _db.Districts.AsNoTracking()
            .Where(d => cityId == null || d.CityId == cityId)
            .OrderBy(d => d.NameRu)
            .Select(d => new DistrictDto(d.Id, d.CityId, d.NameRu, d.NameTj, d.NameEn))
            .ToListAsync(ct);
}
