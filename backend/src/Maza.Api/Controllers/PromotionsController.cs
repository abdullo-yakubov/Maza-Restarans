using Maza.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Maza.Api.Controllers;

public record PublicPromotionDto(long Id, Guid VenueId, string VenueName, string TitleRu, string TitleTj, string TitleEn, string? Description, int? DiscountPercent, DateTimeOffset StartsAt, DateTimeOffset? EndsAt);

[ApiController]
[Route("api/v1/promotions")]
public class PromotionsController : ControllerBase
{
    private readonly MazaDbContext _db;

    public PromotionsController(MazaDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetActive([FromQuery] Guid? venueId, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var query = _db.Promotions.AsNoTracking()
            .Where(p => p.IsActive && p.StartsAt <= now && (p.EndsAt == null || p.EndsAt > now));

        if (venueId is not null)
        {
            query = query.Where(p => p.VenueId == venueId);
        }

        var items = await query.OrderByDescending(p => p.CreatedAt)
            .Select(p => new PublicPromotionDto(p.Id, p.VenueId, p.Venue!.Name, p.TitleRu, p.TitleTj, p.TitleEn, p.Description, p.DiscountPercent, p.StartsAt, p.EndsAt))
            .ToListAsync(ct);

        return Ok(items);
    }
}
