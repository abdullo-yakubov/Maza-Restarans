using System.Security.Claims;
using System.Text.Json;
using Maza.Api.Infrastructure;
using Maza.Application.Assistant;
using Maza.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record SuggestDto(string Query, double? Lat, double? Lng, int? Budget, string? Locale);
public record SurpriseDto(double? Lat, double? Lng);

[ApiController]
[Route("api/v1/assistant")]
public class AssistantController : ControllerBase
{
    private readonly AssistantService _service;
    private readonly IAnalyticsTracker _analyticsTracker;

    public AssistantController(AssistantService service, IAnalyticsTracker analyticsTracker)
    {
        _service = service;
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

    [HttpPost("suggest")]
    public async Task<IActionResult> Suggest([FromBody] SuggestDto dto, CancellationToken ct)
    {
        var result = await _service.SuggestAsync(new SuggestRequest(dto.Query, dto.Lat, dto.Lng, dto.Budget, dto.Locale), ct);
        var metadata = JsonSerializer.Serialize(new { mode = "suggest", query = dto.Query });
        _analyticsTracker.Track(AnalyticsEventTypes.Assistant, HttpContext.GetAnalyticsSessionId(), CurrentUserIdOrNull, null, metadata);
        return Ok(result);
    }

    [HttpPost("surprise")]
    public async Task<IActionResult> Surprise([FromBody] SurpriseDto dto, CancellationToken ct)
    {
        var venue = await _service.SurpriseAsync(new SurpriseRequest(dto.Lat, dto.Lng), ct);
        _analyticsTracker.Track(AnalyticsEventTypes.Assistant, HttpContext.GetAnalyticsSessionId(), CurrentUserIdOrNull, venue?.Id, "{\"mode\":\"surprise\"}");
        return venue is null ? NotFound() : Ok(venue);
    }
}
