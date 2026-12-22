using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Maza.Domain.Content;
using Maza.Domain.Identity;
using Maza.Domain.Venues;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Maza.Tests;

[Collection(MazaApiCollection.Name)]
public class Stage2Tests
{
    private readonly MazaApiFactory _factory;

    public Stage2Tests(MazaApiFactory factory)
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
    public async Task Collections_PublicGet_ReturnsOnlyPublished()
    {
        long collectionId;
        using (var scope = _factory.CreateDbScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
            var published = new Collection { NameRu = "Опубликовано", NameTj = "Т", NameEn = "E", Type = "editorial", IsPublished = true };
            var draft = new Collection { NameRu = "Черновик", NameTj = "Т", NameEn = "E", Type = "editorial", IsPublished = false };
            db.Collections.AddRange(published, draft);
            await db.SaveChangesAsync();
            collectionId = published.Id;
        }

        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/v1/collections");
        response.EnsureSuccessStatusCode();

        var items = await response.Content.ReadFromJsonAsync<JsonElement>();
        var names = items.EnumerateArray().Select(x => x.GetProperty("nameRu").GetString()).ToList();
        Assert.Contains("Опубликовано", names);
        Assert.DoesNotContain("Черновик", names);

        var detailResponse = await client.GetAsync($"/api/v1/collections/{collectionId}");
        detailResponse.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Promotions_PublicGet_ReturnsOnlyActiveForVenue()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var manager = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(manager, categoryId, cityId);

        var client = _factory.CreateAuthenticatedClient(manager, "VenueManager");
        var createResponse = await client.PostAsJsonAsync($"/api/v1/manage/venues/{venueId}/promotions", new
        {
            titleRu = "Скидка 20%", titleTj = "Т", titleEn = "E", description = "test",
            discountPercent = 20, startsAt = DateTimeOffset.UtcNow.AddDays(-1), endsAt = DateTimeOffset.UtcNow.AddDays(30), isActive = true,
        });
        createResponse.EnsureSuccessStatusCode();

        var publicClient = _factory.CreateClient();
        var response = await publicClient.GetAsync($"/api/v1/promotions?venueId={venueId}");
        response.EnsureSuccessStatusCode();

        var items = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(items.GetArrayLength() >= 1);
    }

    [Fact]
    public async Task Promotions_Manage_WithoutOwnership_Returns403()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId);
        var otherManager = await CreateUserAsync(cityId);

        var client = _factory.CreateAuthenticatedClient(otherManager, "VenueManager");
        var response = await client.GetAsync($"/api/v1/manage/venues/{venueId}/promotions");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Loyalty_Scan_AddsPointsToBalance()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var venueOwner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(venueOwner, categoryId, cityId);
        var userId = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(userId, "User");

        var before = await client.GetFromJsonAsync<JsonElement>("/api/v1/loyalty/me");
        var beforeBalance = before.GetProperty("pointsBalance").GetInt32();

        var scanResponse = await client.PostAsJsonAsync("/api/v1/loyalty/scan", new { qrOrReceipt = "QR123", venueId });
        scanResponse.EnsureSuccessStatusCode();

        var after = await scanResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(after.GetProperty("pointsBalance").GetInt32() > beforeBalance);
    }

    [Fact]
    public async Task Follows_FollowThenUnfollow_UpdatesFollowingList()
    {
        var cityId = await GetCityIdAsync();
        var userA = await CreateUserAsync(cityId);
        var userB = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(userA, "User");

        var followResponse = await client.PostAsync($"/api/v1/users/{userB}/follow", null);
        Assert.Equal(HttpStatusCode.NoContent, followResponse.StatusCode);

        var following = await client.GetFromJsonAsync<JsonElement>("/api/v1/users/me/following");
        Assert.Equal(1, following.GetArrayLength());

        var unfollowResponse = await client.DeleteAsync($"/api/v1/users/{userB}/follow");
        Assert.Equal(HttpStatusCode.NoContent, unfollowResponse.StatusCode);

        var followingAfter = await client.GetFromJsonAsync<JsonElement>("/api/v1/users/me/following");
        Assert.Equal(0, followingAfter.GetArrayLength());
    }

    [Fact]
    public async Task Follows_FollowSelf_Returns400()
    {
        var cityId = await GetCityIdAsync();
        var userA = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(userA, "User");

        var response = await client.PostAsync($"/api/v1/users/{userA}/follow", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GiftCertificates_Create_GeneratesUniqueCodeAndListsForBuyer()
    {
        var cityId = await GetCityIdAsync();
        var buyer = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(buyer, "User");

        var createResponse = await client.PostAsJsonAsync("/api/v1/gift-certificates", new { recipientPhone = "+992900000099", amount = 200 });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.StartsWith("GC-", created.GetProperty("code").GetString());

        var listResponse = await client.GetFromJsonAsync<JsonElement>("/api/v1/gift-certificates/me");
        Assert.True(listResponse.GetArrayLength() >= 1);
    }

    [Fact]
    public async Task VotingRoom_CreateVoteAndGetResult_Works()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId);

        var roomOwner = await CreateUserAsync(cityId);
        var ownerClient = _factory.CreateAuthenticatedClient(roomOwner, "User");

        var createResponse = await ownerClient.PostAsJsonAsync("/api/v1/voting-rooms", new { venueIds = new[] { venueId } });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var shareCode = created.GetProperty("shareCode").GetString()!;

        var voterId = await CreateUserAsync(cityId);
        var voterClient = _factory.CreateAuthenticatedClient(voterId, "User");
        var voteResponse = await voterClient.PostAsJsonAsync($"/api/v1/voting-rooms/{shareCode}/vote", new { venueId, vote = true });
        Assert.Equal(HttpStatusCode.NoContent, voteResponse.StatusCode);

        var publicClient = _factory.CreateClient();
        var resultResponse = await publicClient.GetAsync($"/api/v1/voting-rooms/{shareCode}/result");
        resultResponse.EnsureSuccessStatusCode();
        var result = await resultResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(1, result.GetProperty("candidates")[0].GetProperty("votesFor").GetInt32());
    }

    [Fact]
    public async Task Assistant_Suggest_ReturnsSuggestionsWithoutError()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        await CreateVenueAsync(owner, categoryId, cityId);

        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/assistant/suggest", new { query = "плов", budget = 200 });
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Assistant_Surprise_ReturnsVenueOrNotFound()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/assistant/surprise", new { });

        Assert.True(response.StatusCode is HttpStatusCode.OK or HttpStatusCode.NotFound);
    }
}
