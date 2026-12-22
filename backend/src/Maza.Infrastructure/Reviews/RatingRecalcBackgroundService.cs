using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Maza.Infrastructure.Reviews;

public class RatingRecalcBackgroundService : BackgroundService
{
    private readonly ChannelRatingRecalcQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<RatingRecalcBackgroundService> _logger;

    public RatingRecalcBackgroundService(
        ChannelRatingRecalcQueue queue,
        IServiceScopeFactory scopeFactory,
        IConnectionMultiplexer redis,
        ILogger<RatingRecalcBackgroundService> logger)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _redis = redis;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var venueId in _queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await RecalculateAsync(venueId, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to recalculate rating for venue {VenueId}", venueId);
            }
        }
    }

    private async Task RecalculateAsync(Guid venueId, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();

        var reviews = await db.Reviews
            .Where(r => r.VenueId == venueId && r.Status == "published")
            .Select(r => new { r.RatingFood, r.RatingService, r.RatingAtmosphere, r.RatingPrice, r.RatingCleanliness, r.VisitVerified })
            .ToListAsync(ct);

        var venue = await db.Venues.FirstOrDefaultAsync(v => v.Id == venueId, ct);
        if (venue is null)
        {
            return;
        }

        if (reviews.Count == 0)
        {
            venue.RatingOverall = 0;
            venue.ReviewsCount = 0;
        }
        else
        {
            // Verified visits carry full weight, unverified ones count for half — a soft signal
            // rather than an outright rejection, since geolocation can be spoofed (see README).
            decimal weightedSum = 0;
            decimal weightTotal = 0;
            foreach (var r in reviews)
            {
                var weight = r.VisitVerified ? 1.0m : 0.5m;
                var avg = (r.RatingFood + r.RatingService + r.RatingAtmosphere + r.RatingPrice + r.RatingCleanliness) / 5.0m;
                weightedSum += avg * weight;
                weightTotal += weight;
            }

            venue.RatingOverall = weightTotal > 0 ? Math.Round(weightedSum / weightTotal, 2) : 0;
            venue.ReviewsCount = reviews.Count;
        }

        await db.SaveChangesAsync(ct);

        await _redis.GetDatabase().KeyDeleteAsync($"venues:detail:{venueId}");
    }
}
