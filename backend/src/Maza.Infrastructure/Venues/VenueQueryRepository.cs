using Maza.Application.Venues;
using Maza.Domain.Venues;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace Maza.Infrastructure.Venues;

public class VenueQueryRepository : IVenueQueryRepository
{
    private static readonly GeometryFactory Geo = new(new PrecisionModel(), 4326);

    private readonly MazaDbContext _db;

    public VenueQueryRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<VenueListItemDto>> GetVenuesAsync(VenueListFilter filter, CancellationToken ct = default)
    {
        var (weekday, time) = OpenNowCalculator.NowInDushanbe();
        Point? point = filter.Lat is not null && filter.Lng is not null
            ? Geo.CreatePoint(new Coordinate(filter.Lng.Value, filter.Lat.Value))
            : null;

        var query = _db.Venues.AsNoTracking().Where(v => v.Status == "published");
        query = ApplyCommonFilters(query, filter.Q, filter.Category, filter.Cuisines, filter.PriceLevel,
            filter.MinPrice, filter.MaxPrice, filter.RatingMin, filter.DistrictId, filter.Purpose,
            filter.Features, filter.Dish, filter.Halal, filter.HasAlcohol, filter.OpenNow, filter.IsRamadanMenu, weekday, time);

        if (point is not null && filter.RadiusMeters is not null)
        {
            query = query.Where(v => v.Location != null && v.Location.IsWithinDistance(point, filter.RadiusMeters.Value));
        }

        var totalCount = await query.CountAsync(ct);

        var projected = query.Select(v => new
        {
            v.Id,
            v.Name,
            CategoryCode = v.Category!.Code,
            v.PriceLevel,
            v.AvgCheck,
            v.RatingOverall,
            v.ReviewsCount,
            v.IsHalal,
            v.IsVerified,
            v.CreatedAt,
            v.OccupancyStatus,
            IsSecretGuestVerified = v.SecretGuestVerifiedAt != null,
            CoverUrl = v.Media.Where(m => m.IsCover).Select(m => m.Url).FirstOrDefault()
                ?? v.Media.OrderBy(m => m.SortOrder).Select(m => m.Url).FirstOrDefault(),
            CuisineCodes = v.VenueCuisines.Select(vc => vc.Cuisine!.Code).ToArray(),
            FeatureCodes = v.VenueFeatures.Select(vf => vf.Feature!.Code).ToArray(),
            OpenNow = v.Hours.Any(h => h.Weekday == weekday && h.OpenTime <= time && time < h.CloseTime),
            DistanceMeters = point != null ? v.Location!.Distance(point) : (double?)null,
        });

        projected = filter.Sort switch
        {
            VenueSort.PriceAsc => projected.OrderBy(v => v.AvgCheck ?? int.MaxValue),
            VenueSort.PriceDesc => projected.OrderByDescending(v => v.AvgCheck ?? int.MinValue),
            VenueSort.New => projected.OrderByDescending(v => v.CreatedAt),
            VenueSort.Rating => projected.OrderByDescending(v => v.RatingOverall),
            VenueSort.Distance => point != null
                ? projected.OrderBy(v => v.DistanceMeters)
                : projected.OrderByDescending(v => v.ReviewsCount),
            _ => projected.OrderByDescending(v => v.ReviewsCount).ThenByDescending(v => v.RatingOverall),
        };

        var page = await projected
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(ct);

        var items = page.Select(v => new VenueListItemDto(
            v.Id, v.Name, v.CategoryCode, v.PriceLevel, v.AvgCheck, v.RatingOverall, v.ReviewsCount,
            v.DistanceMeters, v.IsHalal, v.IsVerified, v.CoverUrl, v.OpenNow, v.CuisineCodes, v.FeatureCodes,
            v.OccupancyStatus, v.IsSecretGuestVerified))
            .ToList();

        return new PagedResult<VenueListItemDto>(totalCount, filter.Page, filter.PageSize, items);
    }

    public async Task<VenueDetailDto?> GetVenueDetailAsync(Guid id, CancellationToken ct = default)
    {
        var (weekday, time) = OpenNowCalculator.NowInDushanbe();

        var venue = await _db.Venues.AsNoTracking()
            .Where(v => v.Id == id && v.Status == "published")
            .Select(v => new
            {
                v.Id, v.Name, CategoryCode = v.Category!.Code, v.Description, v.Address,
                v.Location,
                v.AvgCheck, v.PriceLevel, v.Phone, v.IsHalal, v.HasAlcohol, v.IsVerified,
                v.Capacity, v.PricesMatchMenuScore, v.PortionsMatchPhotoScore, v.RatingOverall, v.ReviewsCount,
                v.OccupancyStatus,
                IsSecretGuestVerified = v.SecretGuestVerifiedAt != null,
                Media = v.Media.OrderBy(m => m.SortOrder).Select(m => new VenueMediaDto(m.Id, m.Type, m.Url, m.IsCover, m.SortOrder)).ToArray(),
                Hours = v.Hours.Select(h => new VenueHoursDto(h.Weekday, h.OpenTime.ToString("HH:mm"), h.CloseTime.ToString("HH:mm"), h.IsRamadan)).ToArray(),
                OpenNow = v.Hours.Any(h => h.Weekday == weekday && h.OpenTime <= time && time < h.CloseTime),
                Features = v.VenueFeatures.Select(vf => new FeatureDto(vf.Feature!.Code, vf.Feature.NameRu, vf.Feature.NameTj, vf.Feature.NameEn, vf.Feature.Icon)).ToArray(),
                Cuisines = v.VenueCuisines.Select(vc => new CuisineDto(vc.Cuisine!.Code, vc.Cuisine.NameRu, vc.Cuisine.NameTj, vc.Cuisine.NameEn)).ToArray(),
                AvgFood = v.Reviews.Where(r => r.Status == "published").Average(r => (decimal?)r.RatingFood) ?? 0,
                AvgService = v.Reviews.Where(r => r.Status == "published").Average(r => (decimal?)r.RatingService) ?? 0,
                AvgAtmosphere = v.Reviews.Where(r => r.Status == "published").Average(r => (decimal?)r.RatingAtmosphere) ?? 0,
                AvgPrice = v.Reviews.Where(r => r.Status == "published").Average(r => (decimal?)r.RatingPrice) ?? 0,
                AvgCleanliness = v.Reviews.Where(r => r.Status == "published").Average(r => (decimal?)r.RatingCleanliness) ?? 0,
            })
            .FirstOrDefaultAsync(ct);

        if (venue is null)
        {
            return null;
        }

        return new VenueDetailDto(
            venue.Id, venue.Name, venue.CategoryCode, venue.Description, venue.Address,
            venue.Location?.Y, venue.Location?.X, venue.AvgCheck, venue.PriceLevel, venue.Phone,
            venue.IsHalal, venue.HasAlcohol, venue.IsVerified, venue.Capacity,
            venue.PricesMatchMenuScore, venue.PortionsMatchPhotoScore,
            venue.RatingOverall, venue.ReviewsCount,
            new RatingBreakdownDto(venue.AvgFood, venue.AvgService, venue.AvgAtmosphere, venue.AvgPrice, venue.AvgCleanliness),
            venue.Media, venue.Hours, venue.OpenNow, venue.Features, venue.Cuisines,
            venue.OccupancyStatus, venue.IsSecretGuestVerified);
    }

    public async Task<MenuCategoryDto[]?> GetVenueMenuAsync(Guid id, CancellationToken ct = default)
    {
        var venueExists = await _db.Venues.AnyAsync(v => v.Id == id && v.Status == "published", ct);
        if (!venueExists)
        {
            return null;
        }

        var categories = await _db.MenuCategories.AsNoTracking()
            .Where(c => c.VenueId == id)
            .OrderBy(c => c.SortOrder)
            .Select(c => new MenuCategoryDto(
                c.Id, c.NameRu, c.NameTj, c.NameEn,
                c.Items.Select(i => new MenuItemDto(i.Id, i.Name, i.Description, i.Price, i.PhotoUrl, i.Dish != null ? i.Dish.Code : null, i.IsHalal)).ToArray()))
            .ToArrayAsync(ct);

        return categories;
    }

    public async Task<PagedResult<ReviewListItemDto>?> GetVenueReviewsAsync(Guid id, ReviewSort sort, int page, int pageSize, Guid? currentUserId = null, CancellationToken ct = default)
    {
        var venueExists = await _db.Venues.AnyAsync(v => v.Id == id && v.Status == "published", ct);
        if (!venueExists)
        {
            return null;
        }

        var query = _db.Reviews.AsNoTracking().Where(r => r.VenueId == id && r.Status == "published");

        var totalCount = await query.CountAsync(ct);

        var projected = query.Select(r => new
        {
            r.Id,
            Nickname = r.User!.Nickname,
            r.User.AvatarUrl,
            r.User.IsExpert,
            r.RatingFood, r.RatingService, r.RatingAtmosphere, r.RatingPrice, r.RatingCleanliness,
            r.Text, r.Purpose, r.VisitVerified, r.CreatedAt,
            Tags = r.Tags.Select(t => t.Tag).ToArray(),
            MediaUrls = r.Media.Select(m => m.Url).ToArray(),
            LikesCount = r.Likes.Count,
            LikedByMe = currentUserId != null && r.Likes.Any(l => l.UserId == currentUserId),
            Reply = r.Replies.OrderByDescending(rep => rep.CreatedAt).Select(rep => new ReviewReplyDto(rep.Text, rep.CreatedAt)).FirstOrDefault(),
        });

        projected = sort == ReviewSort.Helpful
            ? projected.OrderByDescending(r => r.LikesCount).ThenByDescending(r => r.CreatedAt)
            : projected.OrderByDescending(r => r.CreatedAt);

        var pageData = await projected.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        var items = pageData.Select(r => new ReviewListItemDto(
            r.Id,
            new ReviewUserDto(r.Nickname, r.AvatarUrl, r.IsExpert),
            new RatingBreakdownDto(r.RatingFood, r.RatingService, r.RatingAtmosphere, r.RatingPrice, r.RatingCleanliness),
            r.Text, r.Tags, r.Purpose, r.MediaUrls, r.LikesCount, r.LikedByMe, r.VisitVerified, r.CreatedAt, r.Reply))
            .ToList();

        return new PagedResult<ReviewListItemDto>(totalCount, page, pageSize, items);
    }

    public async Task<(MapPointDto[] Points, int Total)> GetMapPointsAsync(VenueMapFilter filter, CancellationToken ct = default)
    {
        var (weekday, time) = OpenNowCalculator.NowInDushanbe();

        // ST_X/ST_Y have no `geography` overload in PostGIS, only ST_Intersects/ST_DWithin/ST_Distance do,
        // so the bbox is expressed as a polygon and matched with Intersects() instead of comparing X/Y.
        var bboxRing = new[]
        {
            new Coordinate(filter.MinLng, filter.MinLat),
            new Coordinate(filter.MaxLng, filter.MinLat),
            new Coordinate(filter.MaxLng, filter.MaxLat),
            new Coordinate(filter.MinLng, filter.MaxLat),
            new Coordinate(filter.MinLng, filter.MinLat),
        };
        var bboxPolygon = Geo.CreatePolygon(bboxRing);

        var query = _db.Venues.AsNoTracking()
            .Where(v => v.Status == "published" && v.Location != null && v.Location.Intersects(bboxPolygon));

        query = ApplyCommonFilters(query, null, filter.Category, filter.Cuisines, filter.PriceLevel,
            null, null, filter.RatingMin, null, filter.Purpose, filter.Features, filter.Dish,
            filter.Halal, filter.HasAlcohol, filter.OpenNow, filter.IsRamadanMenu, weekday, time);

        const int limit = 500;
        var total = await query.CountAsync(ct);

        var rows = await query
            .OrderByDescending(v => v.ReviewsCount)
            .Take(limit)
            .Select(v => new { v.Id, v.Name, v.Location, CategoryCode = v.Category!.Code, v.PriceLevel, v.RatingOverall, v.IsVerified })
            .ToArrayAsync(ct);

        var points = rows
            .Where(v => v.Location is not null)
            .Select(v => new MapPointDto(v.Id, v.Name, v.Location!.Y, v.Location.X, v.CategoryCode, v.PriceLevel, v.RatingOverall, v.IsVerified))
            .ToArray();

        return (points, total);
    }

    public async Task<int?> GetCurrentAvgCheckAsync(Guid id, CancellationToken ct = default)
        => await _db.Venues.Where(v => v.Id == id && v.Status == "published").Select(v => v.AvgCheck).FirstOrDefaultAsync(ct);

    public async Task<PriceHistoryPointDto[]?> GetPriceHistoryAsync(Guid id, CancellationToken ct = default)
    {
        var venueExists = await _db.Venues.AnyAsync(v => v.Id == id && v.Status == "published", ct);
        if (!venueExists) return null;

        return await _db.VenuePriceHistory.AsNoTracking()
            .Where(p => p.VenueId == id)
            .OrderBy(p => p.Date)
            .Select(p => new PriceHistoryPointDto(p.Date, p.AvgCheck))
            .ToArrayAsync(ct);
    }

    private static IQueryable<Venue> ApplyCommonFilters(
        IQueryable<Venue> query, string? q, string? category, string[] cuisines, short? priceLevel,
        int? minPrice, int? maxPrice, decimal? ratingMin, long? districtId, string? purpose,
        string[] features, string? dish, bool? halal, bool? hasAlcohol, bool? openNow, bool? isRamadanMenu, short weekday, TimeOnly time)
    {
        if (!string.IsNullOrWhiteSpace(q))
        {
            // Real PostgreSQL FTS (ts_vector/ts_query, Russian dictionary) over name+description,
            // backed by the GIN expression index added in AddVenueFtsIndexes, plus pg_trgm fuzzy
            // matching on the name (typo-tolerant) and a plain ILIKE fallback on menu items/cuisine
            // names (FR-SEARCH-1: "Полнотекстовый поиск ... PostgreSQL FTS / pg_trgm").
            query = query.Where(v =>
                EF.Functions.ToTsVector("russian", v.Name + " " + (v.Description ?? "")).Matches(EF.Functions.PlainToTsQuery("russian", q)) ||
                EF.Functions.TrigramsSimilarity(v.Name, q) > 0.3 ||
                v.MenuItems.Any(mi => EF.Functions.ILike(mi.Name, $"%{q}%")) ||
                v.VenueCuisines.Any(vc => EF.Functions.ILike(vc.Cuisine!.NameRu, $"%{q}%")));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(v => v.Category!.Code == category);
        }

        if (cuisines.Length > 0)
        {
            // ANY of the given cuisines (OR semantics).
            query = query.Where(v => v.VenueCuisines.Any(vc => cuisines.Contains(vc.Cuisine!.Code)));
        }

        if (priceLevel is not null)
        {
            query = query.Where(v => v.PriceLevel == priceLevel);
        }

        if (minPrice is not null)
        {
            query = query.Where(v => v.AvgCheck >= minPrice);
        }

        if (maxPrice is not null)
        {
            query = query.Where(v => v.AvgCheck <= maxPrice);
        }

        if (ratingMin is not null)
        {
            query = query.Where(v => v.RatingOverall >= ratingMin);
        }

        if (districtId is not null)
        {
            query = query.Where(v => v.DistrictId == districtId);
        }

        if (!string.IsNullOrWhiteSpace(purpose))
        {
            // Venues table has no dedicated "purpose" column; we match venues that have at
            // least one published review tagged with the requested purpose.
            query = query.Where(v => v.Reviews.Any(r => r.Status == "published" && r.Purpose == purpose));
        }

        if (features.Length > 0)
        {
            // ALL of the given features must be present (AND semantics).
            query = query.Where(v => features.All(fc => v.VenueFeatures.Any(vf => vf.Feature!.Code == fc)));
        }

        if (!string.IsNullOrWhiteSpace(dish))
        {
            query = query.Where(v => v.MenuItems.Any(mi => mi.Dish != null && mi.Dish.Code == dish));
        }

        if (halal is not null)
        {
            query = query.Where(v => v.IsHalal == halal);
        }

        if (hasAlcohol is not null)
        {
            query = query.Where(v => v.HasAlcohol == hasAlcohol);
        }

        if (openNow == true)
        {
            query = query.Where(v => v.Hours.Any(h => h.Weekday == weekday && h.OpenTime <= time && time < h.CloseTime));
        }

        if (isRamadanMenu == true)
        {
            query = query.Where(v => v.Hours.Any(h => h.IsRamadan));
        }

        return query;
    }
}
