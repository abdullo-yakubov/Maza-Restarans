using System.Text.Json;
using Maza.Application.Manage;
using Maza.Domain.Bookings;
using Maza.Domain.Cabinet;
using Maza.Domain.Menu;
using Maza.Domain.Venues;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace Maza.Infrastructure.Manage;

public class ManageRepository : IManageRepository
{
    private static readonly GeometryFactory Geo = new(new PrecisionModel(), 4326);

    private readonly MazaDbContext _db;

    public ManageRepository(MazaDbContext db)
    {
        _db = db;
    }

    public Task<bool> UserOwnsVenueAsync(Guid userId, Guid venueId, CancellationToken ct = default)
        => _db.Venues.AnyAsync(v => v.Id == venueId &&
            (v.OwnerId == userId || v.VenueStaffEntries.Any(s => s.UserId == userId)), ct);

    public Task<bool> UserIsOwnerAsync(Guid userId, Guid venueId, CancellationToken ct = default)
        => _db.Venues.AnyAsync(v => v.Id == venueId && v.OwnerId == userId, ct);

    public async Task<IReadOnlyList<ManageVenueListItemDto>> GetMyVenuesAsync(Guid userId, CancellationToken ct = default)
        => await _db.Venues.AsNoTracking()
            .Where(v => v.OwnerId == userId || v.VenueStaffEntries.Any(s => s.UserId == userId))
            .Select(v => new ManageVenueListItemDto(v.Id, v.Name, v.Category!.Code, v.Status, v.IsVerified))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<VenueStaffDto>> GetStaffAsync(Guid venueId, CancellationToken ct = default)
        => await _db.VenueStaff.AsNoTracking().Where(s => s.VenueId == venueId)
            .Select(s => new VenueStaffDto(s.Id, s.UserId, s.User!.Nickname, s.User.Phone, s.Role))
            .ToListAsync(ct);

    public async Task<bool> AddStaffAsync(Guid venueId, Guid userId, string role, CancellationToken ct = default)
    {
        var venueExists = await _db.Venues.AnyAsync(v => v.Id == venueId, ct);
        var userExists = await _db.Users.AnyAsync(u => u.Id == userId, ct);
        if (!venueExists || !userExists) return false;

        var already = await _db.VenueStaff.AnyAsync(s => s.VenueId == venueId && s.UserId == userId, ct);
        if (already) return true;

        _db.VenueStaff.Add(new VenueStaff { VenueId = venueId, UserId = userId, Role = role });
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task RemoveStaffAsync(Guid venueId, long staffId, CancellationToken ct = default)
    {
        var staff = await _db.VenueStaff.FirstOrDefaultAsync(s => s.Id == staffId && s.VenueId == venueId, ct);
        if (staff is null) return;
        _db.VenueStaff.Remove(staff);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<ManageVenueDetailDto?> GetVenueDetailAsync(Guid venueId, CancellationToken ct = default)
    {
        var venue = await _db.Venues.AsNoTracking()
            .Where(v => v.Id == venueId)
            .Select(v => new
            {
                v.Id, v.Name, v.Description, v.Address, v.Location, v.Phone, v.AvgCheck, v.PriceLevel,
                v.IsHalal, v.HasAlcohol, v.Capacity, v.CategoryId, v.DistrictId, v.Status, v.IsVerified,
                CuisineIds = v.VenueCuisines.Select(vc => vc.CuisineId).ToArray(),
                FeatureIds = v.VenueFeatures.Select(vf => vf.FeatureId).ToArray(),
            })
            .FirstOrDefaultAsync(ct);

        if (venue is null)
        {
            return null;
        }

        return new ManageVenueDetailDto(
            venue.Id, venue.Name, venue.Description, venue.Address, venue.Location?.Y, venue.Location?.X,
            venue.Phone, venue.AvgCheck, venue.PriceLevel, venue.IsHalal, venue.HasAlcohol, venue.Capacity,
            venue.CategoryId, venue.DistrictId, venue.Status, venue.IsVerified, venue.CuisineIds, venue.FeatureIds);
    }

    public async Task UpdateVenueProfileAsync(Guid venueId, UpdateVenueProfileRequest request, CancellationToken ct = default)
    {
        var venue = await _db.Venues
            .Include(v => v.VenueCuisines)
            .Include(v => v.VenueFeatures)
            .FirstOrDefaultAsync(v => v.Id == venueId, ct);
        if (venue is null) return;

        venue.Name = request.Name;
        venue.Description = request.Description;
        venue.Address = request.Address;
        venue.Location = request.Lat is not null && request.Lng is not null
            ? Geo.CreatePoint(new Coordinate(request.Lng.Value, request.Lat.Value))
            : venue.Location;
        venue.Phone = request.Phone;
        venue.AvgCheck = request.AvgCheck;
        venue.PriceLevel = request.PriceLevel;
        venue.IsHalal = request.IsHalal;
        venue.HasAlcohol = request.HasAlcohol;
        venue.Capacity = request.Capacity;
        venue.CategoryId = request.CategoryId;
        venue.DistrictId = request.DistrictId;
        venue.Status = request.Status;
        venue.UpdatedAt = DateTimeOffset.UtcNow;

        _db.VenueCuisines.RemoveRange(venue.VenueCuisines);
        foreach (var cuisineId in request.CuisineIds.Distinct())
        {
            venue.VenueCuisines.Add(new VenueCuisine { VenueId = venueId, CuisineId = cuisineId });
        }

        _db.VenueFeatures.RemoveRange(venue.VenueFeatures);
        foreach (var featureId in request.FeatureIds.Distinct())
        {
            venue.VenueFeatures.Add(new VenueFeature { VenueId = venueId, FeatureId = featureId });
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateOccupancyAsync(Guid venueId, string status, CancellationToken ct = default)
    {
        var venue = await _db.Venues.FirstOrDefaultAsync(v => v.Id == venueId, ct);
        if (venue is null) return;

        venue.OccupancyStatus = status;
        venue.OccupancyUpdatedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpsertMenuAsync(Guid venueId, MenuCategoryUpsert[] categories, CancellationToken ct = default)
    {
        // Simplified "upsert": the whole menu for the venue is replaced from the submitted
        // payload rather than diffed item-by-item — easier to reason about for an MVP editor
        // that always sends the full menu state.
        var existingCategories = await _db.MenuCategories.Include(c => c.Items).Where(c => c.VenueId == venueId).ToListAsync(ct);
        _db.MenuItems.RemoveRange(existingCategories.SelectMany(c => c.Items));
        _db.MenuCategories.RemoveRange(existingCategories);
        await _db.SaveChangesAsync(ct);

        foreach (var cat in categories)
        {
            var category = new MenuCategory
            {
                VenueId = venueId,
                NameRu = cat.NameRu,
                NameTj = cat.NameTj,
                NameEn = cat.NameEn,
                SortOrder = cat.SortOrder,
            };
            foreach (var item in cat.Items)
            {
                category.Items.Add(new MenuItem
                {
                    VenueId = venueId,
                    Name = item.Name,
                    Description = item.Description,
                    Price = item.Price,
                    DishId = item.DishId,
                    PhotoUrl = item.PhotoUrl,
                    IsAvailable = item.IsAvailable,
                    IsHalal = item.IsHalal,
                });
            }
            _db.MenuCategories.Add(category);
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task UpsertHoursAsync(Guid venueId, HoursUpsert[] hours, CancellationToken ct = default)
    {
        var existing = await _db.VenueHours.Where(h => h.VenueId == venueId).ToListAsync(ct);
        _db.VenueHours.RemoveRange(existing);
        await _db.SaveChangesAsync(ct);

        foreach (var h in hours)
        {
            _db.VenueHours.Add(new VenueHours
            {
                VenueId = venueId,
                Weekday = h.Weekday,
                OpenTime = TimeOnly.Parse(h.OpenTime),
                CloseTime = TimeOnly.Parse(h.CloseTime),
                IsRamadan = h.IsRamadan,
            });
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task<ManageMediaDto[]> AddMediaAsync(Guid venueId, string type, string url, CancellationToken ct = default)
    {
        var maxOrder = await _db.VenueMedia.Where(m => m.VenueId == venueId).Select(m => (int?)m.SortOrder).MaxAsync(ct) ?? -1;
        var hasCover = await _db.VenueMedia.AnyAsync(m => m.VenueId == venueId && m.IsCover, ct);
        _db.VenueMedia.Add(new VenueMedia { VenueId = venueId, Type = type, Url = url, SortOrder = maxOrder + 1, IsCover = !hasCover });
        await _db.SaveChangesAsync(ct);
        return await GetMediaAsync(venueId, ct);
    }

    public async Task<ManageMediaDto[]> GetMediaAsync(Guid venueId, CancellationToken ct = default)
        => await _db.VenueMedia.AsNoTracking().Where(m => m.VenueId == venueId).OrderBy(m => m.SortOrder)
            .Select(m => new ManageMediaDto(m.Id, m.Type, m.Url, m.IsCover, m.SortOrder))
            .ToArrayAsync(ct);

    public async Task DeleteMediaAsync(Guid venueId, long mediaId, CancellationToken ct = default)
    {
        var media = await _db.VenueMedia.FirstOrDefaultAsync(m => m.VenueId == venueId && m.Id == mediaId, ct);
        if (media is not null)
        {
            _db.VenueMedia.Remove(media);
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task SetCoverMediaAsync(Guid venueId, long mediaId, CancellationToken ct = default)
    {
        var allMedia = await _db.VenueMedia.Where(m => m.VenueId == venueId).ToListAsync(ct);
        foreach (var m in allMedia)
        {
            m.IsCover = m.Id == mediaId;
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<VacancyDto>> GetVacanciesAsync(Guid venueId, CancellationToken ct = default)
        => await _db.Vacancies.AsNoTracking().Where(v => v.VenueId == venueId).OrderByDescending(v => v.CreatedAt)
            .Select(v => new VacancyDto(v.Id, v.Position, v.Description, v.Salary, v.Contact, v.Status, v.CreatedAt))
            .ToListAsync(ct);

    public async Task<VacancyDto> CreateVacancyAsync(Guid venueId, UpsertVacancyRequest request, CancellationToken ct = default)
    {
        var vacancy = new Vacancy
        {
            VenueId = venueId,
            Position = request.Position,
            Description = request.Description,
            Salary = request.Salary,
            Contact = request.Contact,
            Status = request.Status ?? "open",
        };
        _db.Vacancies.Add(vacancy);
        await _db.SaveChangesAsync(ct);
        return new VacancyDto(vacancy.Id, vacancy.Position, vacancy.Description, vacancy.Salary, vacancy.Contact, vacancy.Status, vacancy.CreatedAt);
    }

    public async Task<bool> UpdateVacancyAsync(Guid venueId, long vacancyId, UpsertVacancyRequest request, CancellationToken ct = default)
    {
        var vacancy = await _db.Vacancies.FirstOrDefaultAsync(v => v.Id == vacancyId && v.VenueId == venueId, ct);
        if (vacancy is null) return false;

        vacancy.Position = request.Position;
        vacancy.Description = request.Description;
        vacancy.Salary = request.Salary;
        vacancy.Contact = request.Contact;
        if (request.Status is not null) vacancy.Status = request.Status;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteVacancyAsync(Guid venueId, long vacancyId, CancellationToken ct = default)
    {
        var vacancy = await _db.Vacancies.FirstOrDefaultAsync(v => v.Id == vacancyId && v.VenueId == venueId, ct);
        if (vacancy is null) return false;
        _db.Vacancies.Remove(vacancy);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<SubscriptionDto> GetSubscriptionAsync(Guid venueId, CancellationToken ct = default)
    {
        var sub = await _db.Subscriptions.FirstOrDefaultAsync(s => s.VenueId == venueId, ct);
        if (sub is null)
        {
            sub = new Subscription { VenueId = venueId, Plan = "basic" };
            _db.Subscriptions.Add(sub);
            await _db.SaveChangesAsync(ct);
        }
        return new SubscriptionDto(sub.Plan, sub.Status, sub.StartedAt, sub.ExpiresAt);
    }

    public async Task<CampaignDto> CreateCampaignAsync(Guid venueId, CreateCampaignRequest request, CancellationToken ct = default)
    {
        var campaign = new PromotionCampaign
        {
            VenueId = venueId,
            Type = request.Type,
            Status = "pending",
            Budget = request.Budget,
            StartsAt = request.StartsAt,
            EndsAt = request.EndsAt,
        };
        _db.PromotionCampaigns.Add(campaign);
        await _db.SaveChangesAsync(ct);
        return new CampaignDto(campaign.Id, campaign.Type, campaign.Status, campaign.Budget, campaign.StartsAt, campaign.EndsAt, campaign.Impressions, campaign.Clicks, campaign.CreatedAt);
    }

    public async Task<IReadOnlyList<CampaignDto>> GetCampaignsAsync(Guid venueId, CancellationToken ct = default)
        => await _db.PromotionCampaigns.AsNoTracking()
            .Where(c => c.VenueId == venueId)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CampaignDto(c.Id, c.Type, c.Status, c.Budget, c.StartsAt, c.EndsAt, c.Impressions, c.Clicks, c.CreatedAt))
            .ToListAsync(ct);

    public async Task<bool> CancelCampaignAsync(Guid venueId, long campaignId, CancellationToken ct = default)
    {
        var campaign = await _db.PromotionCampaigns.FirstOrDefaultAsync(c => c.Id == campaignId && c.VenueId == venueId, ct);
        if (campaign is null || campaign.Status != "pending")
        {
            return false;
        }

        campaign.Status = "cancelled";
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<ManageReviewDto>> GetVenueReviewsAsync(Guid venueId, string? status, CancellationToken ct = default)
    {
        var query = _db.Reviews.AsNoTracking().Where(r => r.VenueId == venueId);
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status == status);
        }

        return await query.OrderByDescending(r => r.CreatedAt)
            .Select(r => new ManageReviewDto(
                r.Id, r.User!.Nickname, r.RatingFood, r.RatingService, r.RatingAtmosphere, r.RatingPrice, r.RatingCleanliness,
                r.Text, r.Status, r.VisitVerified, r.CreatedAt,
                r.Replies.OrderByDescending(rep => rep.CreatedAt).Select(rep => rep.Text).FirstOrDefault()))
            .ToListAsync(ct);
    }

    public async Task<StatsSummaryDto> GetStatsAsync(Guid venueId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var rows = await _db.VenueStatsDaily.AsNoTracking()
            .Where(s => s.VenueId == venueId && s.Date >= from && s.Date <= to)
            .OrderBy(s => s.Date)
            .ToListAsync(ct);

        var series = rows.Select(r => new StatsDayPoint(r.Date, r.Views, r.Calls, r.Routes, r.Clicks, r.Bookings)).ToArray();

        var totalViews = rows.Sum(r => r.Views);
        var totalBookings = rows.Sum(r => r.Bookings);
        var conversionRate = totalViews > 0 ? Math.Round((decimal)totalBookings / totalViews * 100, 2) : 0m;

        return new StatsSummaryDto(
            totalViews, rows.Sum(r => r.Calls), rows.Sum(r => r.Routes),
            rows.Sum(r => r.Clicks), totalBookings, conversionRate, series);
    }

    public async Task<IReadOnlyList<ManageBookingDto>> GetVenueBookingsAsync(Guid venueId, string? status, CancellationToken ct = default)
    {
        var query = _db.Bookings.AsNoTracking().Where(b => b.VenueId == venueId);
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(b => b.Status == status);
        }

        return await query.OrderByDescending(b => b.CreatedAt)
            .Select(b => new ManageBookingDto(
                b.Id, b.User!.Nickname, b.BookingDate, b.BookingTime, b.GuestsCount, b.Status,
                b.PrepaymentAmount, b.Payment != null ? b.Payment.Status : null, b.Note, b.CreatedAt))
            .ToListAsync(ct);
    }

    public Task<string?> GetBookingStatusAsync(Guid venueId, Guid bookingId, CancellationToken ct = default)
        => _db.Bookings.Where(b => b.Id == bookingId && b.VenueId == venueId).Select(b => (string?)b.Status).FirstOrDefaultAsync(ct);

    public async Task UpdateBookingStatusAsync(Guid venueId, Guid bookingId, string status, CancellationToken ct = default)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId && b.VenueId == venueId, ct);
        if (booking is null) return;

        booking.Status = status;
        booking.UpdatedAt = DateTimeOffset.UtcNow;
        if (status == "cancelled")
        {
            booking.CancelledAt = DateTimeOffset.UtcNow;
            booking.CancellationReason = "Cancelled by venue manager";
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<AvailabilityBlockDto>> GetAvailabilityBlocksAsync(Guid venueId, CancellationToken ct = default)
        => await _db.AvailabilityBlocks.AsNoTracking().Where(ab => ab.VenueId == venueId).OrderBy(ab => ab.BlockedDate)
            .Select(ab => new AvailabilityBlockDto(ab.Id, ab.BlockedDate, ab.FromTime != null ? ab.FromTime.Value.ToString("HH:mm") : null, ab.ToTime != null ? ab.ToTime.Value.ToString("HH:mm") : null, ab.Reason))
            .ToListAsync(ct);

    public async Task<long> CreateAvailabilityBlockAsync(Guid venueId, CreateAvailabilityBlockRequest request, CancellationToken ct = default)
    {
        var block = new AvailabilityBlock
        {
            VenueId = venueId,
            BlockedDate = request.BlockedDate,
            FromTime = request.FromTime is not null ? TimeOnly.Parse(request.FromTime) : null,
            ToTime = request.ToTime is not null ? TimeOnly.Parse(request.ToTime) : null,
            Reason = request.Reason,
        };
        _db.AvailabilityBlocks.Add(block);
        await _db.SaveChangesAsync(ct);
        return block.Id;
    }

    public async Task<bool> DeleteAvailabilityBlockAsync(Guid venueId, long blockId, CancellationToken ct = default)
    {
        var block = await _db.AvailabilityBlocks.FirstOrDefaultAsync(ab => ab.Id == blockId && ab.VenueId == venueId, ct);
        if (block is null) return false;
        _db.AvailabilityBlocks.Remove(block);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IReadOnlyList<ManageBanquetRequestDto>> GetVenueBanquetRequestsAsync(Guid venueId, string? status, CancellationToken ct = default)
    {
        var query = _db.BanquetRequests.AsNoTracking().Where(r => r.VenueId == venueId);
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status == status);
        }

        var rows = await query.OrderByDescending(r => r.CreatedAt)
            .Select(r => new { r.Id, UserNickname = r.User!.Nickname, r.Occasion, r.GuestsCount, r.EventDate, r.BudgetEstimate, r.NeedsJson, r.Status, r.CreatedAt })
            .ToListAsync(ct);

        return rows.Select(r => new ManageBanquetRequestDto(
            r.Id, r.UserNickname, r.Occasion, r.GuestsCount, r.EventDate, r.BudgetEstimate,
            r.NeedsJson is null ? Array.Empty<string>() : JsonSerializer.Deserialize<string[]>(r.NeedsJson) ?? Array.Empty<string>(),
            r.Status, r.CreatedAt)).ToList();
    }

    public Task<string?> GetBanquetRequestStatusAsync(Guid venueId, Guid requestId, CancellationToken ct = default)
        => _db.BanquetRequests.Where(r => r.Id == requestId && r.VenueId == venueId).Select(r => (string?)r.Status).FirstOrDefaultAsync(ct);

    public async Task UpdateBanquetRequestStatusAsync(Guid venueId, Guid requestId, string status, CancellationToken ct = default)
    {
        var request = await _db.BanquetRequests.FirstOrDefaultAsync(r => r.Id == requestId && r.VenueId == venueId, ct);
        if (request is null) return;

        request.Status = status;
        request.UpdatedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<ManagePromotionDto>> GetPromotionsAsync(Guid venueId, CancellationToken ct = default)
        => await _db.Promotions.AsNoTracking().Where(p => p.VenueId == venueId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new ManagePromotionDto(p.Id, p.TitleRu, p.TitleTj, p.TitleEn, p.Description, p.DiscountPercent, p.StartsAt, p.EndsAt, p.IsPaid, p.IsActive))
            .ToListAsync(ct);

    public async Task<ManagePromotionDto> CreatePromotionAsync(Guid venueId, UpsertPromotionRequest request, CancellationToken ct = default)
    {
        var promotion = new Maza.Domain.Loyalty.Promotion
        {
            VenueId = venueId,
            TitleRu = request.TitleRu,
            TitleTj = request.TitleTj,
            TitleEn = request.TitleEn,
            Description = request.Description,
            DiscountPercent = request.DiscountPercent,
            StartsAt = request.StartsAt,
            EndsAt = request.EndsAt,
            IsActive = request.IsActive,
        };
        _db.Promotions.Add(promotion);
        await _db.SaveChangesAsync(ct);
        return new ManagePromotionDto(promotion.Id, promotion.TitleRu, promotion.TitleTj, promotion.TitleEn, promotion.Description, promotion.DiscountPercent, promotion.StartsAt, promotion.EndsAt, promotion.IsPaid, promotion.IsActive);
    }

    public async Task<bool> UpdatePromotionAsync(Guid venueId, long promotionId, UpsertPromotionRequest request, CancellationToken ct = default)
    {
        var promotion = await _db.Promotions.FirstOrDefaultAsync(p => p.Id == promotionId && p.VenueId == venueId, ct);
        if (promotion is null) return false;

        promotion.TitleRu = request.TitleRu;
        promotion.TitleTj = request.TitleTj;
        promotion.TitleEn = request.TitleEn;
        promotion.Description = request.Description;
        promotion.DiscountPercent = request.DiscountPercent;
        promotion.StartsAt = request.StartsAt;
        promotion.EndsAt = request.EndsAt;
        promotion.IsActive = request.IsActive;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeletePromotionAsync(Guid venueId, long promotionId, CancellationToken ct = default)
    {
        var promotion = await _db.Promotions.FirstOrDefaultAsync(p => p.Id == promotionId && p.VenueId == venueId, ct);
        if (promotion is null) return false;
        _db.Promotions.Remove(promotion);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
