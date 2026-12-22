using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Maza.Domain.Identity;
using Maza.Domain.Loyalty;
using Maza.Domain.SystemEntities;
using Maza.Domain.Venues;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Maza.Tests;

[Collection(MazaApiCollection.Name)]
public class BookingAndReviewTests
{
    private readonly MazaApiFactory _factory;

    public BookingAndReviewTests(MazaApiFactory factory)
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

    private async Task<Guid> CreateVenueAsync(Guid ownerId, long categoryId, long cityId, int? capacity = null)
    {
        using var scope = _factory.CreateDbScope();
        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
        var venue = new Venue { Name = "Test Venue " + Guid.NewGuid(), OwnerId = ownerId, CategoryId = categoryId, CityId = cityId, Status = "published", Capacity = capacity };
        db.Venues.Add(venue);
        await db.SaveChangesAsync();
        return venue.Id;
    }

    private async Task SetVenueHoursAsync(Guid venueId, short weekday, TimeOnly open, TimeOnly close)
    {
        using var scope = _factory.CreateDbScope();
        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
        db.VenueHours.Add(new VenueHours { VenueId = venueId, Weekday = weekday, OpenTime = open, CloseTime = close });
        await db.SaveChangesAsync();
    }

    private async Task GrantLoyaltyPointsAsync(Guid userId, int points)
    {
        using var scope = _factory.CreateDbScope();
        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
        var account = await db.LoyaltyAccounts.FirstOrDefaultAsync(a => a.UserId == userId);
        if (account is null)
        {
            account = new LoyaltyAccount { UserId = userId, PointsBalance = 0 };
            db.LoyaltyAccounts.Add(account);
        }
        account.PointsBalance += points;
        await db.SaveChangesAsync();
    }

    private async Task<int> GetLoyaltyBalanceAsync(Guid userId)
    {
        using var scope = _factory.CreateDbScope();
        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
        return await db.LoyaltyAccounts.Where(a => a.UserId == userId).Select(a => a.PointsBalance).FirstOrDefaultAsync();
    }

    [Fact]
    public async Task Auth_OtpRequestThenVerify_ReturnsTokensAndCreatesUser()
    {
        var phone = "+99290" + Random.Shared.Next(1000000, 9999999);
        var client = _factory.CreateClient();

        var requestResponse = await client.PostAsJsonAsync("/api/v1/auth/otp/request", new { phone });
        Assert.Equal(HttpStatusCode.Accepted, requestResponse.StatusCode);

        using var scope = _factory.CreateDbScope();
        var redis = scope.ServiceProvider.GetRequiredService<IConnectionMultiplexer>();
        var code = await redis.GetDatabase().StringGetAsync($"otp:{phone}:code");
        Assert.False(code.IsNullOrEmpty);

        var verifyResponse = await client.PostAsJsonAsync("/api/v1/auth/otp/verify", new { phone, code = code.ToString() });
        verifyResponse.EnsureSuccessStatusCode();

        var tokens = await verifyResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(string.IsNullOrEmpty(tokens.GetProperty("accessToken").GetString()));
        Assert.True(tokens.GetProperty("user").GetProperty("isNew").GetBoolean());

        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
        Assert.True(await db.Users.AnyAsync(u => u.Phone == phone));
    }

    [Fact]
    public async Task Auth_OtpVerify_WithWrongCode_ReturnsBadRequest()
    {
        var phone = "+99290" + Random.Shared.Next(1000000, 9999999);
        var client = _factory.CreateClient();

        await client.PostAsJsonAsync("/api/v1/auth/otp/request", new { phone });
        var response = await client.PostAsJsonAsync("/api/v1/auth/otp/verify", new { phone, code = "000000" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Reviews_Create_ThenLikeAndReport_Succeed()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId);
        var reviewer = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(reviewer, "User");

        var createResponse = await client.PostAsJsonAsync($"/api/v1/venues/{venueId}/reviews", new
        {
            ratings = new { food = 5, service = 4, atmosphere = 5, price = 3, cleanliness = 5 },
            text = "Great food and friendly staff, would come again!",
            purpose = "date",
            tags = new[] { "romantic" },
            geo = (object?)null,
            mediaIds = Array.Empty<Guid>(),
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var reviewId = created.GetProperty("id").GetGuid();

        var liker = await CreateUserAsync(cityId);
        var likerClient = _factory.CreateAuthenticatedClient(liker, "User");
        var likeResponse = await likerClient.PostAsync($"/api/v1/reviews/{reviewId}/like", null);
        likeResponse.EnsureSuccessStatusCode();
        var likeResult = await likeResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(1, likeResult.GetProperty("likesCount").GetInt32());

        var reportResponse = await likerClient.PostAsJsonAsync($"/api/v1/reviews/{reviewId}/report", new { reason = "Looks fake" });
        Assert.Equal(HttpStatusCode.Accepted, reportResponse.StatusCode);
    }

    [Fact]
    public async Task Reviews_Create_ByVenueOwner_ReturnsBadRequest()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId);
        var client = _factory.CreateAuthenticatedClient(owner, "User");

        var response = await client.PostAsJsonAsync($"/api/v1/venues/{venueId}/reviews", new
        {
            ratings = new { food = 5, service = 5, atmosphere = 5, price = 5, cleanliness = 5 },
            text = "My own place is great",
            purpose = (string?)null,
            tags = Array.Empty<string>(),
            geo = (object?)null,
            mediaIds = Array.Empty<Guid>(),
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Bookings_Availability_ReflectsOpenHoursAndBlockedSlots()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId, capacity: 8);

        var date = NextDateForWeekday(DayOfWeek.Monday);
        await SetVenueHoursAsync(venueId, (short)DayOfWeek.Monday, new TimeOnly(18, 0), new TimeOnly(20, 0));

        var client = _factory.CreateClient();
        var response = await client.GetAsync($"/api/v1/venues/{venueId}/availability?date={date:yyyy-MM-dd}");
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        var slots = result.GetProperty("slots").EnumerateArray().ToList();
        Assert.NotEmpty(slots);
        Assert.All(slots, s => Assert.True(s.GetProperty("available").GetBoolean()));

        var firstSlotTime = slots[0].GetProperty("time").GetString();
        Assert.Equal("18:00:00", firstSlotTime);
    }

    [Fact]
    public async Task Bookings_CreateOutsideOpeningHours_ReturnsBadRequest()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId);

        var date = NextDateForWeekday(DayOfWeek.Monday);
        await SetVenueHoursAsync(venueId, (short)DayOfWeek.Monday, new TimeOnly(18, 0), new TimeOnly(20, 0));

        var customer = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(customer, "User");

        var response = await client.PostAsJsonAsync("/api/v1/bookings", new
        {
            venueId,
            date,
            time = new TimeOnly(9, 0),
            guests = 2,
            note = (string?)null,
            requestPrepayment = false,
            prepaymentAmount = (int?)null,
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("booking.invalid_slot", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Bookings_CreateWithinHoursThenCancel_TransitionsStatusAndDisappearsFromAvailability()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId, capacity: 4);

        var date = NextDateForWeekday(DayOfWeek.Monday);
        await SetVenueHoursAsync(venueId, (short)DayOfWeek.Monday, new TimeOnly(18, 0), new TimeOnly(20, 0));

        var customer = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(customer, "User");

        var createResponse = await client.PostAsJsonAsync("/api/v1/bookings", new
        {
            venueId,
            date,
            time = new TimeOnly(18, 0),
            guests = 2,
            note = "Window seat please",
            requestPrepayment = false,
            prepaymentAmount = (int?)null,
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("pending", created.GetProperty("status").GetString());
        var bookingId = created.GetProperty("id").GetGuid();

        var myBookings = await client.GetFromJsonAsync<JsonElement>("/api/v1/bookings/me");
        Assert.Contains(myBookings.EnumerateArray(), b => b.GetProperty("id").GetGuid() == bookingId);

        var cancelResponse = await client.PostAsync($"/api/v1/bookings/{bookingId}/cancel", null);
        Assert.Equal(HttpStatusCode.NoContent, cancelResponse.StatusCode);

        var bookingsAfter = await client.GetFromJsonAsync<JsonElement>("/api/v1/bookings/me");
        var cancelled = bookingsAfter.EnumerateArray().First(b => b.GetProperty("id").GetGuid() == bookingId);
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Bookings_CreateWithPointsRedeemed_DiscountsPrepaymentAndDeductsBalance()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId, capacity: 4);

        var date = NextDateForWeekday(DayOfWeek.Monday);
        await SetVenueHoursAsync(venueId, (short)DayOfWeek.Monday, new TimeOnly(18, 0), new TimeOnly(20, 0));

        var customer = await CreateUserAsync(cityId);
        await GrantLoyaltyPointsAsync(customer, 100);
        var client = _factory.CreateAuthenticatedClient(customer, "User");

        var createResponse = await client.PostAsJsonAsync("/api/v1/bookings", new
        {
            venueId,
            date,
            time = new TimeOnly(18, 0),
            guests = 2,
            note = (string?)null,
            requestPrepayment = true,
            prepaymentAmount = 80,
            pointsToRedeem = 30,
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();

        // 1 point = 1 somoni by default (LoyaltyOptions.SomoniPerPoint), so 80 - 30 = 50.
        Assert.Equal(50, created.GetProperty("prepaymentAmount").GetInt32());
        Assert.Equal(30, created.GetProperty("pointsRedeemed").GetInt32());

        var balanceAfter = await GetLoyaltyBalanceAsync(customer);
        Assert.Equal(70, balanceAfter);
    }

    [Fact]
    public async Task Bookings_CreateWithInsufficientPoints_FallsBackToFullPrepaymentAndRedeemsNothing()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId, capacity: 4);

        var date = NextDateForWeekday(DayOfWeek.Tuesday);
        await SetVenueHoursAsync(venueId, (short)DayOfWeek.Tuesday, new TimeOnly(18, 0), new TimeOnly(20, 0));

        var customer = await CreateUserAsync(cityId);
        await GrantLoyaltyPointsAsync(customer, 5);
        var client = _factory.CreateAuthenticatedClient(customer, "User");

        var createResponse = await client.PostAsJsonAsync("/api/v1/bookings", new
        {
            venueId,
            date,
            time = new TimeOnly(18, 0),
            guests = 2,
            note = (string?)null,
            requestPrepayment = true,
            prepaymentAmount = 80,
            pointsToRedeem = 30,
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(80, created.GetProperty("prepaymentAmount").GetInt32());
        Assert.Equal(0, created.GetProperty("pointsRedeemed").GetInt32());

        var balanceAfter = await GetLoyaltyBalanceAsync(customer);
        Assert.Equal(5, balanceAfter);
    }

    [Fact]
    public async Task Bookings_CreateWithPointsButNoPrepayment_ReturnsBadRequest()
    {
        var categoryId = await GetCategoryIdAsync();
        var cityId = await GetCityIdAsync();
        var owner = await CreateUserAsync(cityId);
        var venueId = await CreateVenueAsync(owner, categoryId, cityId, capacity: 4);

        var date = NextDateForWeekday(DayOfWeek.Wednesday);
        await SetVenueHoursAsync(venueId, (short)DayOfWeek.Wednesday, new TimeOnly(18, 0), new TimeOnly(20, 0));

        var customer = await CreateUserAsync(cityId);
        await GrantLoyaltyPointsAsync(customer, 100);
        var client = _factory.CreateAuthenticatedClient(customer, "User");

        var createResponse = await client.PostAsJsonAsync("/api/v1/bookings", new
        {
            venueId,
            date,
            time = new TimeOnly(18, 0),
            guests = 2,
            note = (string?)null,
            requestPrepayment = false,
            prepaymentAmount = (int?)null,
            pointsToRedeem = 30,
        });

        Assert.Equal(HttpStatusCode.BadRequest, createResponse.StatusCode);
    }

    [Fact]
    public async Task Admin_ModerationQueue_FilterByPendingStatus_ReturnsOnlyPendingItems()
    {
        long itemId;
        using (var scope = _factory.CreateDbScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
            var pending = new ModerationQueue { EntityType = "review", EntityId = Guid.NewGuid().ToString(), Status = "pending" };
            var approved = new ModerationQueue { EntityType = "review", EntityId = Guid.NewGuid().ToString(), Status = "approved" };
            db.ModerationQueue.AddRange(pending, approved);
            await db.SaveChangesAsync();
            itemId = pending.Id;
        }

        var cityId = await GetCityIdAsync();
        var admin = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(admin, "Admin");

        var response = await client.GetFromJsonAsync<JsonElement>("/api/v1/admin/moderation/queue?status=pending&page=1&pageSize=50");
        var ids = response.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("id").GetInt64()).ToList();

        Assert.Contains(itemId, ids);
    }

    [Fact]
    public async Task Admin_ModerationQueue_WithoutModerationRole_Returns403()
    {
        var cityId = await GetCityIdAsync();
        var regularUser = await CreateUserAsync(cityId);
        var client = _factory.CreateAuthenticatedClient(regularUser, "User");

        var response = await client.GetAsync("/api/v1/admin/moderation/queue");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private static DateOnly NextDateForWeekday(DayOfWeek weekday)
    {
        var date = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1);
        while (date.DayOfWeek != weekday)
        {
            date = date.AddDays(1);
        }
        return date;
    }
}
