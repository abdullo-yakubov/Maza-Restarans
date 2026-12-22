using System.Text.Json;
using Maza.Application.Admin;
using Maza.Domain.Cabinet;
using Maza.Domain.Catalog;
using Maza.Domain.Content;
using Maza.Domain.Geo;
using Maza.Domain.Identity;
using Maza.Domain.SystemEntities;
using Maza.Domain.Venues;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Admin;

public class AdminRepository : IAdminRepository
{
    private readonly MazaDbContext _db;

    public AdminRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<AdminUserDto>> GetUsersAsync(string? phone, string? role, string? status, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _db.Users.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(phone)) query = query.Where(u => u.Phone.Contains(phone));
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(u => u.Status == status);
        if (!string.IsNullOrWhiteSpace(role)) query = query.Where(u => u.UserRoles.Any(ur => ur.Role!.Code == role));

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(u => u.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(u => new AdminUserDto(u.Id, u.Phone, u.Nickname, u.Level, u.IsExpert, u.Status,
                u.UserRoles.Select(ur => ur.Role!.Code).ToArray(), u.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<AdminUserDto>(total, page, pageSize, items);
    }

    public async Task<bool> UpdateUserAsync(Guid userId, UpdateUserRequest request, CancellationToken ct = default)
    {
        var user = await _db.Users.Include(u => u.UserRoles).FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null) return false;

        if (request.Status is not null)
        {
            user.Status = request.Status;
        }

        if (request.Roles is not null)
        {
            var roleEntities = await _db.Roles.Where(r => request.Roles.Contains(r.Code)).ToListAsync(ct);
            _db.UserRoles.RemoveRange(user.UserRoles);
            foreach (var role in roleEntities)
            {
                user.UserRoles.Add(new UserRole { UserId = userId, RoleId = role.Id });
            }
        }

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> SetExpertAsync(Guid userId, bool isExpert, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null) return false;
        user.IsExpert = isExpert;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<PagedResult<AdminVenueDto>> GetVenuesAsync(string? status, bool? verified, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _db.Venues.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(v => v.Status == status);
        if (verified is not null) query = query.Where(v => v.IsVerified == verified);

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(v => v.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(v => new AdminVenueDto(v.Id, v.Name, v.Category!.Code, v.Status, v.IsVerified, v.OwnerId, v.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<AdminVenueDto>(total, page, pageSize, items);
    }

    public async Task<bool> SetVenueVerifiedAsync(Guid venueId, bool verified, CancellationToken ct = default)
    {
        var venue = await _db.Venues.FirstOrDefaultAsync(v => v.Id == venueId, ct);
        if (venue is null) return false;
        venue.IsVerified = verified;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> SetSecretGuestVerifiedAsync(Guid venueId, string? notes, CancellationToken ct = default)
    {
        var venue = await _db.Venues.FirstOrDefaultAsync(v => v.Id == venueId, ct);
        if (venue is null) return false;
        venue.SecretGuestVerifiedAt = DateTimeOffset.UtcNow;
        venue.SecretGuestNotes = notes;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> AssignManagerAsync(Guid venueId, Guid userId, CancellationToken ct = default)
    {
        var venue = await _db.Venues.FirstOrDefaultAsync(v => v.Id == venueId, ct);
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (venue is null || user is null) return false;

        venue.OwnerId = userId;

        var managerRole = await _db.Roles.FirstAsync(r => r.Code == "VenueManager", ct);
        var hasRole = await _db.UserRoles.AnyAsync(ur => ur.UserId == userId && ur.RoleId == managerRole.Id, ct);
        if (!hasRole)
        {
            _db.UserRoles.Add(new UserRole { UserId = userId, RoleId = managerRole.Id });
        }

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> UpdateVenueAsync(Guid venueId, UpdateVenueRequest request, CancellationToken ct = default)
    {
        var venue = await _db.Venues.FirstOrDefaultAsync(v => v.Id == venueId, ct);
        if (venue is null) return false;

        if (request.Name is not null) venue.Name = request.Name;
        if (request.Description is not null) venue.Description = request.Description;
        if (request.Status is not null) venue.Status = request.Status;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteVenueAsync(Guid venueId, CancellationToken ct = default)
    {
        var venue = await _db.Venues.FirstOrDefaultAsync(v => v.Id == venueId, ct);
        if (venue is null) return false;

        venue.Status = "deleted";
        venue.DeletedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<PagedResult<AdminReviewDto>> GetReviewsAsync(string? status, Guid? venueId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _db.Reviews.AsNoTracking().Include(r => r.Venue).Include(r => r.User).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(r => r.Status == status);
        if (venueId is not null) query = query.Where(r => r.VenueId == venueId);

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(r => r.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(r => new AdminReviewDto(r.Id, r.VenueId, r.Venue!.Name, r.UserId, r.User!.Nickname, r.Text,
                r.RatingFood, r.RatingService, r.RatingAtmosphere, r.RatingPrice, r.RatingCleanliness, r.Status, r.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<AdminReviewDto>(total, page, pageSize, items);
    }

    public async Task<bool> DeleteReviewAsync(Guid reviewId, CancellationToken ct = default)
    {
        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId, ct);
        if (review is null) return false;

        review.Status = "deleted";
        review.DeletedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> UpdateReviewStatusAsync(Guid reviewId, string status, CancellationToken ct = default)
    {
        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId, ct);
        if (review is null) return false;

        review.Status = status;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<PagedResult<ModerationItemDto>> GetModerationQueueAsync(string? status, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _db.ModerationQueue.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(m => m.Status == status);

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(m => m.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(m => new ModerationItemDto(m.Id, m.EntityType, m.EntityId, m.Reason, m.Status, m.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<ModerationItemDto>(total, page, pageSize, items);
    }

    public async Task<bool> DecideModerationAsync(long id, ModerationDecisionRequest request, CancellationToken ct = default)
    {
        var item = await _db.ModerationQueue.FirstOrDefaultAsync(m => m.Id == id, ct);
        if (item is null) return false;

        item.Status = request.Approve ? "approved" : "rejected";

        if (item.EntityType == "review" && Guid.TryParse(item.EntityId, out var reviewId))
        {
            var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId, ct);
            if (review is not null)
            {
                if (request.Approve)
                {
                    review.Status = "published";
                }
                else
                {
                    review.Status = "rejected";
                    review.DeletedAt = DateTimeOffset.UtcNow;
                }
            }
        }

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<PagedResult<ReportDto>> GetReportsAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var query = _db.ReviewReports.AsNoTracking();
        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(r => r.Id).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(r => new ReportDto(r.Id, r.ReviewId, r.ReporterId, r.Reason, r.Status, DateTimeOffset.UtcNow))
            .ToListAsync(ct);

        return new PagedResult<ReportDto>(total, page, pageSize, items);
    }

    public async Task<IReadOnlyList<DictionaryItemDto>> GetDictionaryAsync(DictionaryType type, CancellationToken ct = default)
    {
        return type switch
        {
            DictionaryType.Cuisines => await _db.Cuisines.AsNoTracking()
                .Select(x => new DictionaryItemDto(x.Id, x.Code, x.NameRu, x.NameTj, x.NameEn, null)).ToListAsync(ct),
            DictionaryType.Features => await _db.Features.AsNoTracking()
                .Select(x => new DictionaryItemDto(x.Id, x.Code, x.NameRu, x.NameTj, x.NameEn, x.Icon)).ToListAsync(ct),
            DictionaryType.Dishes => await _db.Dishes.AsNoTracking()
                .Select(x => new DictionaryItemDto(x.Id, x.Code, x.NameRu, x.NameTj, x.NameEn, null)).ToListAsync(ct),
            DictionaryType.Categories => await _db.VenueCategories.AsNoTracking()
                .Select(x => new DictionaryItemDto(x.Id, x.Code, x.NameRu, x.NameTj, x.NameEn, null)).ToListAsync(ct),
            DictionaryType.Cities => await _db.Cities.AsNoTracking()
                .Select(x => new DictionaryItemDto(x.Id, null, x.NameRu, x.NameTj, x.NameEn, x.RegionCode)).ToListAsync(ct),
            DictionaryType.Districts => await _db.Districts.AsNoTracking()
                .Select(x => new DictionaryItemDto(x.Id, null, x.NameRu, x.NameTj, x.NameEn, x.CityId.ToString())).ToListAsync(ct),
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };
    }

    public async Task<DictionaryItemDto> CreateDictionaryItemAsync(DictionaryType type, UpsertDictionaryItemRequest request, CancellationToken ct = default)
    {
        long id;
        switch (type)
        {
            case DictionaryType.Cuisines:
                var cuisine = new Cuisine { Code = request.Code ?? string.Empty, NameRu = request.NameRu, NameTj = request.NameTj, NameEn = request.NameEn };
                _db.Cuisines.Add(cuisine);
                await _db.SaveChangesAsync(ct);
                id = cuisine.Id;
                break;
            case DictionaryType.Features:
                var feature = new Feature { Code = request.Code ?? string.Empty, NameRu = request.NameRu, NameTj = request.NameTj, NameEn = request.NameEn, Icon = request.Extra };
                _db.Features.Add(feature);
                await _db.SaveChangesAsync(ct);
                id = feature.Id;
                break;
            case DictionaryType.Dishes:
                var dish = new Dish { Code = request.Code ?? string.Empty, NameRu = request.NameRu, NameTj = request.NameTj, NameEn = request.NameEn };
                _db.Dishes.Add(dish);
                await _db.SaveChangesAsync(ct);
                id = dish.Id;
                break;
            case DictionaryType.Categories:
                var category = new VenueCategory { Code = request.Code ?? string.Empty, NameRu = request.NameRu, NameTj = request.NameTj, NameEn = request.NameEn };
                _db.VenueCategories.Add(category);
                await _db.SaveChangesAsync(ct);
                id = category.Id;
                break;
            case DictionaryType.Cities:
                var city = new City { NameRu = request.NameRu, NameTj = request.NameTj, NameEn = request.NameEn, RegionCode = request.Extra ?? string.Empty };
                _db.Cities.Add(city);
                await _db.SaveChangesAsync(ct);
                id = city.Id;
                break;
            case DictionaryType.Districts:
                var district = new District { NameRu = request.NameRu, NameTj = request.NameTj, NameEn = request.NameEn, CityId = long.Parse(request.Extra ?? "0") };
                _db.Districts.Add(district);
                await _db.SaveChangesAsync(ct);
                id = district.Id;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(type));
        }

        return new DictionaryItemDto(id, request.Code, request.NameRu, request.NameTj, request.NameEn, request.Extra);
    }

    public async Task<bool> UpdateDictionaryItemAsync(DictionaryType type, long id, UpsertDictionaryItemRequest request, CancellationToken ct = default)
    {
        switch (type)
        {
            case DictionaryType.Cuisines:
                var cuisine = await _db.Cuisines.FirstOrDefaultAsync(x => x.Id == id, ct);
                if (cuisine is null) return false;
                cuisine.Code = request.Code ?? cuisine.Code;
                cuisine.NameRu = request.NameRu; cuisine.NameTj = request.NameTj; cuisine.NameEn = request.NameEn;
                break;
            case DictionaryType.Features:
                var feature = await _db.Features.FirstOrDefaultAsync(x => x.Id == id, ct);
                if (feature is null) return false;
                feature.Code = request.Code ?? feature.Code;
                feature.NameRu = request.NameRu; feature.NameTj = request.NameTj; feature.NameEn = request.NameEn; feature.Icon = request.Extra;
                break;
            case DictionaryType.Dishes:
                var dish = await _db.Dishes.FirstOrDefaultAsync(x => x.Id == id, ct);
                if (dish is null) return false;
                dish.Code = request.Code ?? dish.Code;
                dish.NameRu = request.NameRu; dish.NameTj = request.NameTj; dish.NameEn = request.NameEn;
                break;
            case DictionaryType.Categories:
                var category = await _db.VenueCategories.FirstOrDefaultAsync(x => x.Id == id, ct);
                if (category is null) return false;
                category.Code = request.Code ?? category.Code;
                category.NameRu = request.NameRu; category.NameTj = request.NameTj; category.NameEn = request.NameEn;
                break;
            case DictionaryType.Cities:
                var city = await _db.Cities.FirstOrDefaultAsync(x => x.Id == id, ct);
                if (city is null) return false;
                city.NameRu = request.NameRu; city.NameTj = request.NameTj; city.NameEn = request.NameEn;
                city.RegionCode = request.Extra ?? city.RegionCode;
                break;
            case DictionaryType.Districts:
                var district = await _db.Districts.FirstOrDefaultAsync(x => x.Id == id, ct);
                if (district is null) return false;
                district.NameRu = request.NameRu; district.NameTj = request.NameTj; district.NameEn = request.NameEn;
                if (request.Extra is not null) district.CityId = long.Parse(request.Extra);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(type));
        }

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteDictionaryItemAsync(DictionaryType type, long id, CancellationToken ct = default)
    {
        object? entity = type switch
        {
            DictionaryType.Cuisines => await _db.Cuisines.FirstOrDefaultAsync(x => x.Id == id, ct),
            DictionaryType.Features => await _db.Features.FirstOrDefaultAsync(x => x.Id == id, ct),
            DictionaryType.Dishes => await _db.Dishes.FirstOrDefaultAsync(x => x.Id == id, ct),
            DictionaryType.Categories => await _db.VenueCategories.FirstOrDefaultAsync(x => x.Id == id, ct),
            DictionaryType.Cities => await _db.Cities.FirstOrDefaultAsync(x => x.Id == id, ct),
            DictionaryType.Districts => await _db.Districts.FirstOrDefaultAsync(x => x.Id == id, ct),
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };

        if (entity is null) return false;
        _db.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<CollectionDto>> GetCollectionsAsync(CancellationToken ct = default)
        => await _db.Collections.AsNoTracking().Include(c => c.Items)
            .Select(c => new CollectionDto(c.Id, c.NameRu, c.NameTj, c.NameEn, c.Type, c.IsPublished, c.Items.Select(i => i.VenueId).ToArray()))
            .ToListAsync(ct);

    public async Task<CollectionDto> CreateCollectionAsync(UpsertCollectionRequest request, CancellationToken ct = default)
    {
        var collection = new Collection { NameRu = request.NameRu, NameTj = request.NameTj, NameEn = request.NameEn, Type = request.Type, IsPublished = request.IsPublished };
        _db.Collections.Add(collection);
        await _db.SaveChangesAsync(ct);
        return new CollectionDto(collection.Id, collection.NameRu, collection.NameTj, collection.NameEn, collection.Type, collection.IsPublished, Array.Empty<Guid>());
    }

    public async Task<bool> UpdateCollectionAsync(long id, UpsertCollectionRequest request, CancellationToken ct = default)
    {
        var collection = await _db.Collections.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (collection is null) return false;
        collection.NameRu = request.NameRu; collection.NameTj = request.NameTj; collection.NameEn = request.NameEn;
        collection.Type = request.Type; collection.IsPublished = request.IsPublished;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteCollectionAsync(long id, CancellationToken ct = default)
    {
        var collection = await _db.Collections.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (collection is null) return false;
        _db.Collections.Remove(collection);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> AddCollectionItemAsync(long collectionId, Guid venueId, CancellationToken ct = default)
    {
        var exists = await _db.CollectionItems.AnyAsync(i => i.CollectionId == collectionId && i.VenueId == venueId, ct);
        if (exists) return true;
        var maxOrder = await _db.CollectionItems.Where(i => i.CollectionId == collectionId).Select(i => (int?)i.SortOrder).MaxAsync(ct) ?? -1;
        _db.CollectionItems.Add(new CollectionItem { CollectionId = collectionId, VenueId = venueId, SortOrder = maxOrder + 1 });
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> RemoveCollectionItemAsync(long collectionId, Guid venueId, CancellationToken ct = default)
    {
        var item = await _db.CollectionItems.FirstOrDefaultAsync(i => i.CollectionId == collectionId && i.VenueId == venueId, ct);
        if (item is null) return false;
        _db.CollectionItems.Remove(item);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<BannerDto>> GetBannersAsync(CancellationToken ct = default)
        => await _db.Banners.AsNoTracking()
            .Select(b => new BannerDto(b.Id, b.ImageUrl, b.Link, b.Placement, b.IsActive, b.StartsAt, b.EndsAt))
            .ToListAsync(ct);

    public async Task<BannerDto> CreateBannerAsync(UpsertBannerRequest request, CancellationToken ct = default)
    {
        var banner = new Banner { ImageUrl = request.ImageUrl, Link = request.Link, Placement = request.Placement, IsActive = request.IsActive, StartsAt = request.StartsAt, EndsAt = request.EndsAt };
        _db.Banners.Add(banner);
        await _db.SaveChangesAsync(ct);
        return new BannerDto(banner.Id, banner.ImageUrl, banner.Link, banner.Placement, banner.IsActive, banner.StartsAt, banner.EndsAt);
    }

    public async Task<bool> UpdateBannerAsync(long id, UpsertBannerRequest request, CancellationToken ct = default)
    {
        var banner = await _db.Banners.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (banner is null) return false;
        banner.ImageUrl = request.ImageUrl; banner.Link = request.Link; banner.Placement = request.Placement;
        banner.IsActive = request.IsActive; banner.StartsAt = request.StartsAt; banner.EndsAt = request.EndsAt;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteBannerAsync(long id, CancellationToken ct = default)
    {
        var banner = await _db.Banners.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (banner is null) return false;
        _db.Banners.Remove(banner);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<StatsOverviewDto> GetStatsOverviewAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var fromOffset = new DateTimeOffset(from.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        var toOffset = new DateTimeOffset(to.ToDateTime(TimeOnly.MaxValue), TimeSpan.Zero);

        var totalUsers = await _db.Users.CountAsync(ct);
        var activeUsers = await _db.Users.CountAsync(u => u.Status == "active", ct);
        var newUsers = await _db.Users.CountAsync(u => u.CreatedAt >= fromOffset && u.CreatedAt <= toOffset, ct);

        var totalVenues = await _db.Venues.CountAsync(ct);
        var publishedVenues = await _db.Venues.CountAsync(v => v.Status == "published", ct);
        var verifiedVenues = await _db.Venues.CountAsync(v => v.IsVerified, ct);

        var totalReviews = await _db.Reviews.CountAsync(ct);
        var pendingReviews = await _db.Reviews.CountAsync(r => r.Status == "pending", ct);

        var topByViews = await _db.VenueStatsDaily.AsNoTracking()
            .Where(s => s.Date >= from && s.Date <= to)
            .GroupBy(s => s.VenueId)
            .Select(g => new { VenueId = g.Key, Views = g.Sum(x => x.Views) })
            .OrderByDescending(x => x.Views)
            .Take(5)
            .Join(_db.Venues, x => x.VenueId, v => v.Id, (x, v) => new TopVenueDto(v.Id, v.Name, v.RatingOverall, x.Views))
            .ToArrayAsync(ct);

        var topByRating = await _db.Venues.AsNoTracking()
            .Where(v => v.Status == "published")
            .OrderByDescending(v => v.RatingOverall)
            .Take(5)
            .Select(v => new TopVenueDto(v.Id, v.Name, v.RatingOverall, 0))
            .ToArrayAsync(ct);

        return new StatsOverviewDto(totalUsers, activeUsers, newUsers, totalVenues, publishedVenues, verifiedVenues, totalReviews, pendingReviews, topByViews, topByRating);
    }

    public async Task WriteAuditLogAsync(Guid actorId, string action, string entityType, string entityId, string? diff, CancellationToken ct = default)
    {
        _db.AuditLogs.Add(new AuditLog
        {
            ActorId = actorId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Diff = diff,
        });
        await _db.SaveChangesAsync(ct);
    }

    public async Task<PagedResult<AdminSubscriptionDto>> GetSubscriptionsAsync(string? plan, string? status, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _db.Subscriptions.AsNoTracking().Include(s => s.Venue).AsQueryable();
        if (!string.IsNullOrWhiteSpace(plan)) query = query.Where(s => s.Plan == plan);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(s => s.Status == status);

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(s => s.StartedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(s => new AdminSubscriptionDto(s.Id, s.VenueId, s.Venue!.Name, s.Plan, s.Status, s.StartedAt, s.ExpiresAt))
            .ToListAsync(ct);

        return new PagedResult<AdminSubscriptionDto>(total, page, pageSize, items);
    }

    public async Task<bool> UpdateSubscriptionAsync(long id, UpdateSubscriptionRequest request, CancellationToken ct = default)
    {
        var subscription = await _db.Subscriptions.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (subscription is null) return false;
        subscription.Plan = request.Plan;
        subscription.Status = request.Status;
        subscription.ExpiresAt = request.ExpiresAt;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<PagedResult<AdminCampaignDto>> GetCampaignsAsync(string? status, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _db.PromotionCampaigns.AsNoTracking().Include(c => c.Venue).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(c => c.Status == status);

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(c => c.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(c => new AdminCampaignDto(c.Id, c.VenueId, c.Venue!.Name, c.Type, c.Status, c.Budget, c.StartsAt, c.EndsAt, c.Impressions, c.Clicks))
            .ToListAsync(ct);

        return new PagedResult<AdminCampaignDto>(total, page, pageSize, items);
    }

    public async Task<bool> UpdateCampaignStatusAsync(long id, UpdateCampaignStatusRequest request, CancellationToken ct = default)
    {
        var campaign = await _db.PromotionCampaigns.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (campaign is null) return false;
        campaign.Status = request.Status;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<PagedResult<ExpertVerificationDto>> GetExpertVerificationsAsync(string? status, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _db.ExpertVerificationRequests.AsNoTracking().Include(r => r.User).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(r => r.Status == status);

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(r => r.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(r => new ExpertVerificationDto(r.Id, r.UserId, r.User!.Nickname, r.Status, r.Comment, r.DocumentsUrl, r.CreatedAt, r.ReviewedAt))
            .ToListAsync(ct);

        return new PagedResult<ExpertVerificationDto>(total, page, pageSize, items);
    }

    public async Task<bool> DecideExpertVerificationAsync(long id, Guid reviewerId, DecideExpertVerificationRequest request, CancellationToken ct = default)
    {
        var item = await _db.ExpertVerificationRequests.FirstOrDefaultAsync(r => r.Id == id, ct);
        if (item is null) return false;

        item.Status = request.Approve ? "approved" : "rejected";
        item.Comment = request.Comment;
        item.ReviewedById = reviewerId;
        item.ReviewedAt = DateTimeOffset.UtcNow;

        if (request.Approve)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == item.UserId, ct);
            if (user is not null) user.IsExpert = true;
        }

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<TranslationDto>> GetTranslationsAsync(string? entityType, string? entityId, CancellationToken ct = default)
    {
        var query = _db.Translations.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(entityType)) query = query.Where(t => t.EntityType == entityType);
        if (!string.IsNullOrWhiteSpace(entityId)) query = query.Where(t => t.EntityId == entityId);

        return await query.OrderBy(t => t.EntityType).ThenBy(t => t.EntityId).ThenBy(t => t.Field).ThenBy(t => t.Locale)
            .Select(t => new TranslationDto(t.Id, t.EntityType, t.EntityId, t.Field, t.Locale, t.Value))
            .ToListAsync(ct);
    }

    public async Task<TranslationDto> UpsertTranslationAsync(UpsertTranslationRequest request, CancellationToken ct = default)
    {
        var translation = await _db.Translations.FirstOrDefaultAsync(t =>
            t.EntityType == request.EntityType && t.EntityId == request.EntityId &&
            t.Field == request.Field && t.Locale == request.Locale, ct);

        if (translation is null)
        {
            translation = new Translation
            {
                EntityType = request.EntityType,
                EntityId = request.EntityId,
                Field = request.Field,
                Locale = request.Locale,
                Value = request.Value,
            };
            _db.Translations.Add(translation);
        }
        else
        {
            translation.Value = request.Value;
            translation.UpdatedAt = DateTimeOffset.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
        return new TranslationDto(translation.Id, translation.EntityType, translation.EntityId, translation.Field, translation.Locale, translation.Value);
    }

    public async Task<bool> DeleteTranslationAsync(long id, CancellationToken ct = default)
    {
        var translation = await _db.Translations.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (translation is null) return false;
        _db.Translations.Remove(translation);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<FeatureFlagDto>> GetFeatureFlagsAsync(CancellationToken ct = default)
        => await _db.FeatureFlags.AsNoTracking().OrderBy(f => f.Key)
            .Select(f => new FeatureFlagDto(f.Id, f.Key, f.IsEnabled, f.Description))
            .ToListAsync(ct);

    public async Task<FeatureFlagDto> UpsertFeatureFlagAsync(UpsertFeatureFlagRequest request, CancellationToken ct = default)
    {
        var flag = await _db.FeatureFlags.FirstOrDefaultAsync(f => f.Key == request.Key, ct);
        if (flag is null)
        {
            flag = new FeatureFlag { Key = request.Key, IsEnabled = request.IsEnabled, Description = request.Description };
            _db.FeatureFlags.Add(flag);
        }
        else
        {
            flag.IsEnabled = request.IsEnabled;
            flag.Description = request.Description;
            flag.UpdatedAt = DateTimeOffset.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
        return new FeatureFlagDto(flag.Id, flag.Key, flag.IsEnabled, flag.Description);
    }

    public async Task<bool> DeleteFeatureFlagAsync(long id, CancellationToken ct = default)
    {
        var flag = await _db.FeatureFlags.FirstOrDefaultAsync(f => f.Id == id, ct);
        if (flag is null) return false;
        _db.FeatureFlags.Remove(flag);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<PagedResult<AuditLogEntryDto>> GetAuditLogAsync(Guid? actorId, string? entityType, DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _db.AuditLogs.AsNoTracking().Include(a => a.Actor).AsQueryable();
        if (actorId is not null) query = query.Where(a => a.ActorId == actorId);
        if (!string.IsNullOrWhiteSpace(entityType)) query = query.Where(a => a.EntityType == entityType);
        if (from is not null) query = query.Where(a => a.CreatedAt >= new DateTimeOffset(from.Value.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero));
        if (to is not null) query = query.Where(a => a.CreatedAt <= new DateTimeOffset(to.Value.ToDateTime(TimeOnly.MaxValue), TimeSpan.Zero));

        var total = await query.CountAsync(ct);
        var items = await query.OrderByDescending(a => a.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(a => new AuditLogEntryDto(a.Id, a.ActorId, a.Actor != null ? a.Actor.Nickname : null, a.Action, a.EntityType, a.EntityId, a.Diff, a.Ip, a.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<AuditLogEntryDto>(total, page, pageSize, items);
    }
}
