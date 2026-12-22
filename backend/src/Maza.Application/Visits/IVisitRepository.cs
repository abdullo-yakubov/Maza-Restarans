using Maza.Application.Reviews;
using Maza.Application.Venues;

namespace Maza.Application.Visits;

public record VisitDto(long Id, Guid VenueId, string VenueName, DateTimeOffset VisitedAt, bool Verified);

public record AddVisitResult(long VisitId, bool Verified);

public interface IVisitRepository
{
    Task<AddVisitResult> AddVisitAsync(Guid userId, Guid venueId, GeoPoint? geo, int radiusMeters, CancellationToken ct = default);
    Task<PagedResult<VisitDto>> GetMyVisitsAsync(Guid userId, int page, int pageSize, CancellationToken ct = default);
}
