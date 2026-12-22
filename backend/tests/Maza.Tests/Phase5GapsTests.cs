using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Maza.Domain.Cabinet;
using Maza.Domain.Identity;
using Maza.Domain.Venues;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Maza.Tests;

[Collection(MazaApiCollection.Name)]
public class Phase5GapsTests
{
    private readonly MazaApiFactory _factory;

    public Phase5GapsTests(MazaApiFactory factory)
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
    public async Task BillingSubscriptions_WithoutAdminRole_Returns403()
    {
        var cityId = await GetCityIdAsync();
        var managerId = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(managerId, "VenueManager");

        var response = await client.GetAsync("/api/v1/admin/billing/subscriptions");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task BillingSubscriptions_WithAdminRole_ReturnsCreatedSubscription()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId);

        using (var scope = _factory.CreateDbScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
            db.Subscriptions.Add(new Subscription { VenueId = venueId, Plan = "pro", Status = "active" });
            await db.SaveChangesAsync();
        }

        var adminId = await CreateUserAsync(cityId);
        var adminClient = _factory.CreateAuthenticatedClient(adminId, "Admin");

        var response = await adminClient.GetAsync("/api/v1/admin/billing/subscriptions");
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("totalCount").GetInt32() >= 1);
    }

    [Fact]
    public async Task AdminCampaigns_UpdateStatus_WritesAuditLog()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId);

        long campaignId;
        using (var scope = _factory.CreateDbScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
            var campaign = new PromotionCampaign { VenueId = venueId, Type = "top_listing", Status = "pending", Budget = 100 };
            db.PromotionCampaigns.Add(campaign);
            await db.SaveChangesAsync();
            campaignId = campaign.Id;
        }

        var adminId = await CreateUserAsync(cityId);
        var adminClient = _factory.CreateAuthenticatedClient(adminId, "Admin");

        var response = await adminClient.PatchAsync($"/api/v1/admin/campaigns/{campaignId}", JsonContent.Create(new { status = "active" }));
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var verifyScope = _factory.CreateDbScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<MazaDbContext>();
        var campaign2 = await verifyDb.PromotionCampaigns.FirstAsync(c => c.Id == campaignId);
        Assert.Equal("active", campaign2.Status);

        var auditEntry = await verifyDb.AuditLogs.FirstOrDefaultAsync(a => a.Action == "campaign.update_status" && a.EntityId == campaignId.ToString());
        Assert.NotNull(auditEntry);
    }

    [Fact]
    public async Task Manage_CreateCampaign_PersistsBudgetAndDates()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var manager = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(manager, categoryId, cityId);

        var client = _factory.CreateAuthenticatedClient(manager, "VenueManager");
        var startsAt = DateTimeOffset.UtcNow;
        var endsAt = startsAt.AddDays(7);

        var response = await client.PostAsJsonAsync($"/api/v1/manage/venues/{venueId}/campaigns",
            new { type = "top_listing", budget = 250.50m, startsAt, endsAt });
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(250.50m, body.GetProperty("budget").GetDecimal());
    }

    [Fact]
    public async Task ExpertVerification_SubmitThenAdminApprove_SetsUserExpertFlag()
    {
        var cityId = await GetCityIdAsync();
        var userId = await CreateUserAsync(cityId);
        var userClient = _factory.CreateAuthenticatedClient(userId, "User");

        var submitResponse = await userClient.PostAsJsonAsync("/api/v1/users/me/expert-verification", new { comment = "I am a food critic" });
        submitResponse.EnsureSuccessStatusCode();
        var submitBody = await submitResponse.Content.ReadFromJsonAsync<JsonElement>();
        var requestId = submitBody.GetProperty("id").GetInt64();

        var adminId = await CreateUserAsync(cityId);
        var adminClient = _factory.CreateAuthenticatedClient(adminId, "Admin");

        var decideResponse = await adminClient.PatchAsync($"/api/v1/admin/expert-verifications/{requestId}",
            JsonContent.Create(new { approve = true, comment = "looks good" }));
        Assert.Equal(HttpStatusCode.NoContent, decideResponse.StatusCode);

        using var scope = _factory.CreateDbScope();
        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
        var user = await db.Users.FirstAsync(u => u.Id == userId);
        Assert.True(user.IsExpert);
    }

    [Fact]
    public async Task ExpertVerifications_WithoutAdminRole_Returns403()
    {
        var cityId = await GetCityIdAsync();
        var userId = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(userId, "User");

        var response = await client.GetAsync("/api/v1/admin/expert-verifications");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Translations_UpsertAndGet_RoundTrips()
    {
        var cityId = await GetCityIdAsync();
        var contentManagerId = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(contentManagerId, "ContentManager");

        var entityId = Guid.NewGuid().ToString();
        var upsertResponse = await client.PutAsJsonAsync("/api/v1/admin/translations",
            new { entityType = "venue", entityId, field = "description", locale = "tj", value = "Тавсиф" });
        upsertResponse.EnsureSuccessStatusCode();

        var getResponse = await client.GetAsync($"/api/v1/admin/translations?entityType=venue&entityId={entityId}");
        getResponse.EnsureSuccessStatusCode();
        var items = await getResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(1, items.GetArrayLength());
        Assert.Equal("Тавсиф", items[0].GetProperty("value").GetString());
    }

    [Fact]
    public async Task Translations_WithoutContentManagementRole_Returns403()
    {
        var cityId = await GetCityIdAsync();
        var userId = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(userId, "User");

        var response = await client.GetAsync("/api/v1/admin/translations");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task FeatureFlags_UpsertAndPublicReadOnlyShowsEnabled()
    {
        var cityId = await GetCityIdAsync();
        var adminId = await CreateUserAsync(cityId);
        var adminClient = _factory.CreateAuthenticatedClient(adminId, "Admin");

        var flagKey = "promo_banner_" + Guid.NewGuid().ToString("N")[..8];
        var upsertResponse = await adminClient.PutAsJsonAsync("/api/v1/admin/feature-flags",
            new { key = flagKey, isEnabled = true, description = "test flag" });
        upsertResponse.EnsureSuccessStatusCode();

        var publicClient = _factory.CreateClient();
        var publicResponse = await publicClient.GetAsync("/api/v1/feature-flags");
        publicResponse.EnsureSuccessStatusCode();
        var keys = await publicResponse.Content.ReadFromJsonAsync<string[]>();
        Assert.Contains(flagKey, keys);
    }

    [Fact]
    public async Task FeatureFlags_WithoutAdminRole_Returns403()
    {
        var cityId = await GetCityIdAsync();
        var userId = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(userId, "User");

        var response = await client.GetAsync("/api/v1/admin/feature-flags");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AuditLog_WithAdminRole_ReturnsEntryWrittenByPriorAction()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId);
        var adminId = await CreateUserAsync(cityId);
        var adminClient = _factory.CreateAuthenticatedClient(adminId, "Admin");

        await adminClient.PostAsync($"/api/v1/admin/venues/{venueId}/verify", null);

        var response = await adminClient.GetAsync($"/api/v1/admin/audit-log?entityType=venue&actorId={adminId}");
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("totalCount").GetInt32() >= 1);
    }

    [Fact]
    public async Task AuditLog_WithoutAdminRole_Returns403()
    {
        var cityId = await GetCityIdAsync();
        var userId = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(userId, "User");

        var response = await client.GetAsync("/api/v1/admin/audit-log");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task OAuthLogin_WithValidGoogleToken_ReturnsTokensAndCreatesUser()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/auth/oauth/google", new { idToken = "test-google-token" });
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.TryGetProperty("accessToken", out _));
        Assert.Equal("Mock Google User", body.GetProperty("user").GetProperty("nickname").GetString());
    }

    [Fact]
    public async Task AssistantSuggest_WithLocalRuleFallback_ParsesQueryAndReturnsSuggestions()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/assistant/suggest", new { query = "халол чайхона" });
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.TryGetProperty("suggestions", out _));
    }
}
