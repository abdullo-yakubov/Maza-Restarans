using System.Security.Claims;
using Maza.Application.Loyalty;
using Maza.Application.Reviews;
using Maza.Application.Visits;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record AddVisitDto(Guid VenueId, double? Lat, double? Lng);

[ApiController]
[Authorize]
public class VisitsController : ControllerBase
{
    private readonly IVisitRepository _repository;
    private readonly LoyaltyService _loyaltyService;
    private readonly ReviewOptions _options;

    public VisitsController(IVisitRepository repository, LoyaltyService loyaltyService, IOptions<ReviewOptions> options)
    {
        _repository = repository;
        _loyaltyService = loyaltyService;
        _options = options.Value;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("api/v1/visits")]
    public async Task<IActionResult> Add([FromBody] AddVisitDto dto, CancellationToken ct)
    {
        GeoPoint? geo = dto.Lat is not null && dto.Lng is not null ? new GeoPoint(dto.Lat.Value, dto.Lng.Value) : null;
        var result = await _repository.AddVisitAsync(CurrentUserId, dto.VenueId, geo, _options.GeoVerificationRadiusMeters, ct);

        if (result.Verified)
        {
            await _loyaltyService.AwardForVerifiedVisitAsync(CurrentUserId, result.VisitId, ct);
        }

        return Ok(new { verified = result.Verified });
    }

    [HttpGet("api/v1/users/me/visits")]
    public async Task<IActionResult> GetMyVisits([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await _repository.GetMyVisitsAsync(CurrentUserId, Math.Max(1, page), Math.Clamp(pageSize, 1, 50), ct);
        return Ok(result);
    }
}
