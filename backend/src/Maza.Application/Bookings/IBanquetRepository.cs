namespace Maza.Application.Bookings;

public interface IBanquetRepository
{
    Task<bool> VenueExistsPublishedAsync(Guid venueId, CancellationToken ct = default);
    Task<Guid> CreateRequestAsync(Guid venueId, Guid userId, string occasion, int guests, DateOnly eventDate, int? budget, string[]? needs, CancellationToken ct = default);
    Task<IReadOnlyList<BanquetRequestDto>> GetMyRequestsAsync(Guid userId, CancellationToken ct = default);
}
