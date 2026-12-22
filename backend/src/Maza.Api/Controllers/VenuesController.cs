using System.Security.Claims;
using System.Text.Json;
using FluentValidation;
using Maza.Api.Contracts.Venues;
using Maza.Api.Infrastructure;
using Maza.Application.Common;
using Maza.Application.Venues;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

[ApiController]
[Route("api/v1/venues")]
[EnableRateLimiting("PublicApi")]
public class VenuesController : ControllerBase
{
    private readonly VenuesQueryService _service;
    private readonly IValidator<VenuesQueryParams> _listValidator;
    private readonly IValidator<VenuesMapQueryParams> _mapValidator;
    private readonly IEventTracker _eventTracker;
    private readonly IAnalyticsTracker _analyticsTracker;

    public VenuesController(
        VenuesQueryService service, IValidator<VenuesQueryParams> listValidator, IValidator<VenuesMapQueryParams> mapValidator,
        IEventTracker eventTracker, IAnalyticsTracker analyticsTracker)
    {
        _service = service;
        _listValidator = listValidator;
        _mapValidator = mapValidator;
        _eventTracker = eventTracker;
        _analyticsTracker = analyticsTracker;
    }

    private Guid? CurrentUserIdOrNull
    {
        get
        {
            var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            return sub is not null && Guid.TryParse(sub, out var parsed) ? parsed : null;
        }
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<VenueListItemDto>>> GetVenues([FromQuery] VenuesQueryParams query, CancellationToken ct)
    {
        await _listValidator.ValidateAndThrowAsync(query, ct);

        var filter = new VenueListFilter(
            query.Q, query.Category, query.Cuisine, query.PriceLevel, query.MinPrice, query.MaxPrice,
            query.RatingMin, query.Lat, query.Lng, query.Radius, query.District, query.Purpose,
            query.Features, query.Dish, query.Halal, query.HasAlcohol, query.OpenNow, query.IsRamadanMenu,
            ParseSort(query.Sort), query.Page, query.PageSize);

        var result = await _service.GetVenuesAsync(filter, ct);

        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var metadata = JsonSerializer.Serialize(new { q = query.Q, category = query.Category, resultCount = result.TotalCount });
            _analyticsTracker.Track(AnalyticsEventTypes.Search, HttpContext.GetAnalyticsSessionId(), CurrentUserIdOrNull, null, metadata);
        }

        return Ok(result);
    }

    [HttpGet("map")]
    public async Task<ActionResult> GetMap([FromQuery] VenuesMapQueryParams query, CancellationToken ct)
    {
        await _mapValidator.ValidateAndThrowAsync(query, ct);

        var filter = new VenueMapFilter(
            query.MinLat, query.MinLng, query.MaxLat, query.MaxLng, query.Category, query.Cuisine,
            query.PriceLevel, query.RatingMin, query.Purpose, query.Features, query.Dish,
            query.Halal, query.HasAlcohol, query.OpenNow, query.IsRamadanMenu);

        var (points, total) = await _service.GetMapPointsAsync(filter, ct);
        return Ok(new { points, total });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VenueDetailDto>> GetById(Guid id, CancellationToken ct)
    {
        var venue = await _service.GetVenueDetailAsync(id, ct);
        if (venue is not null)
        {
            _eventTracker.Track(id, "view");
            _analyticsTracker.Track(AnalyticsEventTypes.View, HttpContext.GetAnalyticsSessionId(), CurrentUserIdOrNull, id);
        }
        return venue is null ? NotFound() : Ok(venue);
    }

    [HttpGet("{id:guid}/menu")]
    public async Task<ActionResult<MenuCategoryDto[]>> GetMenu(Guid id, CancellationToken ct)
    {
        var menu = await _service.GetVenueMenuAsync(id, ct);
        return menu is null ? NotFound() : Ok(menu);
    }

    [HttpGet("{id:guid}/reviews")]
    public async Task<ActionResult<PagedResult<ReviewListItemDto>>> GetReviews(
        Guid id, [FromQuery] string sort = "new", [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        pageSize = Math.Clamp(pageSize, 1, 50);
        var sortEnum = sort == "helpful" ? ReviewSort.Helpful : ReviewSort.New;

        Guid? currentUserId = null;
        var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (sub is not null && Guid.TryParse(sub, out var parsed))
        {
            currentUserId = parsed;
        }

        var result = await _service.GetVenueReviewsAsync(id, sortEnum, Math.Max(1, page), pageSize, currentUserId, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("{id:guid}/price-history")]
    public async Task<ActionResult> GetPriceHistory(Guid id, CancellationToken ct)
    {
        var points = await _service.GetPriceHistoryAsync(id, ct);
        if (points is null)
        {
            return NotFound();
        }

        if (points.Length == 0)
        {
            var avgCheck = await _service.GetCurrentAvgCheckAsync(id, ct);
            if (avgCheck is not null)
            {
                points = new[] { new PriceHistoryPointDto(DateOnly.FromDateTime(DateTime.UtcNow), avgCheck.Value) };
            }
        }

        return Ok(new { points });
    }

    private static VenueSort ParseSort(string? sort) => sort switch
    {
        "price_asc" => VenueSort.PriceAsc,
        "price_desc" => VenueSort.PriceDesc,
        "new" => VenueSort.New,
        "distance" => VenueSort.Distance,
        "rating" => VenueSort.Rating,
        _ => VenueSort.Popularity,
    };
}
