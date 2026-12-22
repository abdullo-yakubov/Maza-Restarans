using System.Text.Json;
using Maza.Application.Bookings;
using Maza.Domain.Bookings;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Bookings;

public class BanquetRepository : IBanquetRepository
{
    private readonly MazaDbContext _db;

    public BanquetRepository(MazaDbContext db)
    {
        _db = db;
    }

    public Task<bool> VenueExistsPublishedAsync(Guid venueId, CancellationToken ct = default)
        => _db.Venues.AnyAsync(v => v.Id == venueId && v.Status == "published", ct);

    public async Task<Guid> CreateRequestAsync(
        Guid venueId, Guid userId, string occasion, int guests, DateOnly eventDate, int? budget, string[]? needs, CancellationToken ct = default)
    {
        var request = new BanquetRequest
        {
            VenueId = venueId,
            UserId = userId,
            Occasion = occasion,
            GuestsCount = guests,
            EventDate = eventDate,
            BudgetEstimate = budget,
            NeedsJson = needs is { Length: > 0 } ? JsonSerializer.Serialize(needs) : null,
        };
        _db.BanquetRequests.Add(request);
        await _db.SaveChangesAsync(ct);
        return request.Id;
    }

    public async Task<IReadOnlyList<BanquetRequestDto>> GetMyRequestsAsync(Guid userId, CancellationToken ct = default)
    {
        var rows = await _db.BanquetRequests
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new { r.Id, r.VenueId, VenueName = r.Venue!.Name, r.Occasion, r.GuestsCount, r.EventDate, r.BudgetEstimate, r.NeedsJson, r.Status, r.CreatedAt })
            .ToListAsync(ct);

        return rows.Select(r => new BanquetRequestDto(
            r.Id, r.VenueId, r.VenueName, r.Occasion, r.GuestsCount, r.EventDate, r.BudgetEstimate,
            r.NeedsJson is null ? Array.Empty<string>() : JsonSerializer.Deserialize<string[]>(r.NeedsJson) ?? Array.Empty<string>(),
            r.Status, r.CreatedAt)).ToList();
    }
}
