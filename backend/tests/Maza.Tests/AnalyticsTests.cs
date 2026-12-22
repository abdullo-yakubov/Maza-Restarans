using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Maza.Domain.Analytics;
using Maza.Domain.Identity;
using Maza.Infrastructure.Events;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Maza.Tests;

[Collection(MazaApiCollection.Name)]
public class AnalyticsTests
{
    private readonly MazaApiFactory _factory;

    public AnalyticsTests(MazaApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<long> GetCityIdAsync()
    {
        using var scope = _factory.CreateDbScope();
        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
        return await db.Cities.Select(c => c.Id).FirstAsync();
    }

    private async Task<Guid> CreateUserAsync(long cityId)
    {
        using var scope = _factory.CreateDbScope();
        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
        var user = new User { Phone = "+99290" + Random.Shared.Next(1000000, 9999999), Nickname = "test_" + Guid.NewGuid().ToString("N")[..8], DefaultCityId = cityId };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user.Id;
    }

    [Fact]
    public async Task TrackEvent_WithValidPayload_EnqueuesRecordForBackgroundFlush()
    {
        var sessionId = "session-" + Guid.NewGuid();
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/analytics/events", new
        {
            eventType = "search",
            sessionId,
            venueId = (Guid?)null,
            metadata = (string?)null,
        });

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);

        using var scope = _factory.CreateDbScope();
        var tracker = scope.ServiceProvider.GetRequiredService<QueuedAnalyticsTracker>();

        var found = false;
        while (tracker.Reader.TryRead(out var record))
        {
            if (record.SessionId == sessionId && record.EventType == "search")
            {
                found = true;
            }
        }

        Assert.True(found);
    }

    [Fact]
    public async Task TrackEvent_WithUnknownEventType_ReturnsBadRequest()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/analytics/events", new
        {
            eventType = "not_a_real_type",
            sessionId = "session-" + Guid.NewGuid(),
            venueId = (Guid?)null,
            metadata = (string?)null,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AdminFunnel_WithRecordedEvents_ReturnsStepCountsInOrder()
    {
        var cityId = await GetCityIdAsync();
        var user = await CreateUserAsync(cityId);
        var sessionId = "session-" + Guid.NewGuid();

        using (var scope = _factory.CreateDbScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
            var now = DateTimeOffset.UtcNow;
            db.AnalyticsEvents.AddRange(
                new AnalyticsEvent { EventType = "search", SessionId = sessionId, UserId = user, CreatedAt = now },
                new AnalyticsEvent { EventType = "view", SessionId = sessionId, UserId = user, CreatedAt = now.AddSeconds(1) },
                new AnalyticsEvent { EventType = "booking", SessionId = sessionId, UserId = user, CreatedAt = now.AddSeconds(2) });
            await db.SaveChangesAsync();
        }

        var admin = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(admin, "Admin");

        var from = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1));
        var to = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
        var response = await client.GetFromJsonAsync<JsonElement>(
            $"/api/v1/admin/analytics/funnel?steps=search,view,booking&from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}");

        var steps = response.GetProperty("steps").EnumerateArray().ToList();
        Assert.Equal(3, steps.Count);
        Assert.True(steps[0].GetProperty("sessionCount").GetInt32() >= 1);
        Assert.True(steps[1].GetProperty("sessionCount").GetInt32() >= 1);
        Assert.True(steps[2].GetProperty("sessionCount").GetInt32() >= 1);
    }

    [Fact]
    public async Task AdminFunnel_WithoutAdminRole_Returns403()
    {
        var cityId = await GetCityIdAsync();
        var user = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(user, "User");

        var response = await client.GetAsync("/api/v1/admin/analytics/funnel");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
