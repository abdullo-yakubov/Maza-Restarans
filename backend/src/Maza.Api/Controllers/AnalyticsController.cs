using System.Security.Claims;
using Maza.Api.Infrastructure;
using Maza.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record TrackAnalyticsEventDto(string EventType, string SessionId, Guid? VenueId, string? Metadata);

[ApiController]
[Route("api/v1/analytics")]
[EnableRateLimiting("PublicApi")]
public class AnalyticsController : ControllerBase
{
    private const int MaxMetadataLength = 2000;

    private readonly IAnalyticsTracker _tracker;

    public AnalyticsController(IAnalyticsTracker tracker)
    {
        _tracker = tracker;
    }

    [HttpPost("events")]
    public IActionResult Track([FromBody] TrackAnalyticsEventDto dto)
    {
        if (!AnalyticsEventTypes.All.Contains(dto.EventType) || string.IsNullOrWhiteSpace(dto.SessionId))
        {
            return BadRequest();
        }

        Guid? userId = null;
        var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (sub is not null && Guid.TryParse(sub, out var parsed))
        {
            userId = parsed;
        }

        var metadata = dto.Metadata is { Length: > MaxMetadataLength } ? dto.Metadata[..MaxMetadataLength] : dto.Metadata;

        _tracker.Track(dto.EventType, dto.SessionId, userId, dto.VenueId, metadata);
        return Accepted();
    }
}
