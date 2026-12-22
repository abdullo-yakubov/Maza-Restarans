using System.Security.Claims;
using Maza.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record ModerationDecisionDto(bool Approve, string? Reason);

[ApiController]
[Authorize(Policy = "ModerationAccess")]
[Route("api/v1/admin")]
public class AdminModerationController : ControllerBase
{
    private readonly AdminService _service;

    public AdminModerationController(AdminService service)
    {
        _service = service;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("moderation/queue")]
    public async Task<IActionResult> GetQueue([FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await _service.GetModerationQueueAsync(status, Math.Max(1, page), Math.Clamp(pageSize, 1, 100), ct));

    [HttpPatch("moderation/{id:long}")]
    public async Task<IActionResult> Decide(long id, [FromBody] ModerationDecisionDto dto, CancellationToken ct)
    {
        await _service.DecideModerationAsync(CurrentUserId, id, new ModerationDecisionRequest(dto.Approve, dto.Reason), ct);
        return NoContent();
    }

    [HttpGet("reports")]
    public async Task<IActionResult> GetReports([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await _service.GetReportsAsync(Math.Max(1, page), Math.Clamp(pageSize, 1, 100), ct));
}
