using Maza.Domain.Venues;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Maza.Infrastructure.Venues;

/// <summary>Snapshots each published venue's current avg_check once per day so /price-history has real points over time.</summary>
public class VenuePriceHistoryBackgroundService : BackgroundService
{
    private static readonly TimeSpan SnapshotInterval = TimeSpan.FromHours(24);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<VenuePriceHistoryBackgroundService> _logger;

    public VenuePriceHistoryBackgroundService(IServiceScopeFactory scopeFactory, ILogger<VenuePriceHistoryBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await SnapshotAsync(stoppingToken);

        using var timer = new PeriodicTimer(SnapshotInterval);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await SnapshotAsync(stoppingToken);
        }
    }

    private async Task SnapshotAsync(CancellationToken ct)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var venues = await db.Venues.AsNoTracking()
                .Where(v => v.Status == "published" && v.AvgCheck != null)
                .Select(v => new { v.Id, v.AvgCheck })
                .ToListAsync(ct);

            var existingDates = await db.VenuePriceHistory.AsNoTracking()
                .Where(p => p.Date == today)
                .Select(p => p.VenueId)
                .ToListAsync(ct);
            var existing = existingDates.ToHashSet();

            foreach (var venue in venues)
            {
                if (existing.Contains(venue.Id)) continue;
                db.VenuePriceHistory.Add(new VenuePriceHistory { VenueId = venue.Id, Date = today, AvgCheck = venue.AvgCheck!.Value });
            }

            await db.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to snapshot venue price history");
        }
    }
}
