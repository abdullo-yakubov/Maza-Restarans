using Maza.Application.Reviews;
using Maza.Application.Venues;
using Maza.Application.Visits;
using Maza.Domain.UserActions;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace Maza.Infrastructure.Visits;

public class VisitRepository : IVisitRepository
{
    private static readonly GeometryFactory Geo = new(new PrecisionModel(), 4326);

    private readonly MazaDbContext _db;

    public VisitRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<AddVisitResult> AddVisitAsync(Guid userId, Guid venueId, GeoPoint? geo, int radiusMeters, CancellationToken ct = default)
    {
        var verified = false;
        if (geo is not null)
        {
            var point = Geo.CreatePoint(new Coordinate(geo.Lng, geo.Lat));
            verified = await _db.Venues.AnyAsync(
                v => v.Id == venueId && v.Location != null && v.Location.IsWithinDistance(point, radiusMeters), ct);
        }

        var visit = new Visit
        {
            UserId = userId,
            VenueId = venueId,
            VisitedAt = DateTimeOffset.UtcNow,
            Verified = verified,
        };
        _db.Visits.Add(visit);
        await _db.SaveChangesAsync(ct);
        return new AddVisitResult(visit.Id, verified);
    }

    public async Task<PagedResult<VisitDto>> GetMyVisitsAsync(Guid userId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _db.Visits.Where(v => v.UserId == userId).OrderByDescending(v => v.VisitedAt);
        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(v => new VisitDto(v.Id, v.VenueId, v.Venue!.Name, v.VisitedAt, v.Verified))
            .ToListAsync(ct);

        return new PagedResult<VisitDto>(totalCount, page, pageSize, items);
    }
}
