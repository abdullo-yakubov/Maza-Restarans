using System.Net;
using System.Net.Http.Json;
using Maza.Domain.Identity;
using Maza.Domain.Reviews;
using Maza.Domain.SystemEntities;
using Maza.Domain.Venues;
using Maza.Infrastructure.Events;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Maza.Tests;

[Collection(MazaApiCollection.Name)]
public class ManageAndAdminTests
{
    private readonly MazaApiFactory _factory;

    public ManageAndAdminTests(MazaApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<long> GetCategoryIdAsync()
    {
        using var scope = _factory.CreateDbScope();
        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
        return await db.VenueCategories.Select(c => c.Id).FirstAsync();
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

    private async Task<Guid> CreateVenueAsync(Guid ownerId, long categoryId, long cityId)
    {
        using var scope = _factory.CreateDbScope();
        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
        var venue = new Venue { Name = "Test Venue " + Guid.NewGuid(), OwnerId = ownerId, CategoryId = categoryId, CityId = cityId, Status = "published" };
        db.Venues.Add(venue);
        await db.SaveChangesAsync();
        return venue.Id;
    }

    [Fact]
    public async Task Manage_VenueOwnedByOtherManager_Returns403()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();

        var managerA = await CreateUserAsync(cityId);
        var managerB = await CreateUserAsync(cityId);
        var venueOwnedByB = await CreateVenueAsync(managerB, categoryId, cityId);

        var clientA = _factory.CreateAuthenticatedClient(managerA, "VenueManager");

        var response = await clientA.GetAsync($"/api/v1/manage/venues/{venueOwnedByB}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Manage_OwnVenue_IsAccessible()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var manager = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(manager, categoryId, cityId);

        var client = _factory.CreateAuthenticatedClient(manager, "VenueManager");
        var response = await client.GetAsync($"/api/v1/manage/venues/{venueId}");

        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task AdminVerify_WithoutAdminRole_Returns403()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId);

        var managerOnlyId = await CreateUserAsync(cityId);
        var managerOnlyClient = _factory.CreateAuthenticatedClient(managerOnlyId, "VenueManager");

        var response = await managerOnlyClient.PostAsync($"/api/v1/admin/venues/{venueId}/verify", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AdminVerify_WithAdminRole_VerifiesVenueAndWritesAuditLog()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId);
        var adminId = await CreateUserAsync(cityId);

        var adminClient = _factory.CreateAuthenticatedClient(adminId, "Admin");
        var response = await adminClient.PostAsync($"/api/v1/admin/venues/{venueId}/verify", null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var scope = _factory.CreateDbScope();
        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
        var venue = await db.Venues.FirstAsync(v => v.Id == venueId);
        Assert.True(venue.IsVerified);

        var auditEntry = await db.AuditLogs.FirstOrDefaultAsync(a => a.Action == "venue.verify" && a.EntityId == venueId.ToString());
        Assert.NotNull(auditEntry);
        Assert.Equal(adminId, auditEntry!.ActorId);
    }

    [Fact]
    public async Task Moderation_Approve_PublishesReviewAndWritesAuditLog()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId);
        var reviewerId = await CreateUserAsync(cityId);
        long queueId;
        Guid reviewId;

        using (var scope = _factory.CreateDbScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
            var review = new Review { VenueId = venueId, UserId = reviewerId, Status = "pending", Text = "test review" };
            db.Reviews.Add(review);
            await db.SaveChangesAsync();
            reviewId = review.Id;

            var queueItem = new ModerationQueue { EntityType = "review", EntityId = reviewId.ToString(), Status = "pending" };
            db.ModerationQueue.Add(queueItem);
            await db.SaveChangesAsync();
            queueId = queueItem.Id;
        }

        var moderatorId = await CreateUserAsync(cityId);
        var moderatorClient = _factory.CreateAuthenticatedClient(moderatorId, "Moderator");

        var response = await moderatorClient.PatchAsync($"/api/v1/admin/moderation/{queueId}", JsonContent.Create(new { approve = true }));
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var verifyScope = _factory.CreateDbScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<MazaDbContext>();
        var review2 = await verifyDb.Reviews.FirstAsync(r => r.Id == reviewId);
        Assert.Equal("published", review2.Status);

        var auditEntry = await verifyDb.AuditLogs.FirstOrDefaultAsync(a => a.Action == "moderation.approve" && a.EntityId == queueId.ToString());
        Assert.NotNull(auditEntry);
    }

    [Fact]
    public async Task Events_ViewTracking_IncrementsBufferedCounter()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId);

        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/events", new { venueId, type = "view" });
        response.EnsureSuccessStatusCode();

        using var scope = _factory.CreateDbScope();
        var tracker = scope.ServiceProvider.GetRequiredService<BufferedEventTracker>();
        var snapshot = tracker.DrainAll();

        Assert.True(snapshot.TryGetValue((venueId, "view"), out var count) && count >= 1);
    }
}
