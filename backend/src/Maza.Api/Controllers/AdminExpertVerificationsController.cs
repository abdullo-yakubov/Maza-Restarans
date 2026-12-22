using System.Security.Claims;
using Maza.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record DecideExpertVerificationDto(bool Approve, string? Comment);

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/v1/admin/expert-verifications")]
public class AdminExpertVerificationsController : ControllerBase
{
    private readonly AdminService _service;

    public AdminExpertVerificationsController(AdminService service)
    {
        _service = service;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetRequests([FromQuery] string? status,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await _service.GetExpertVerificationsAsync(status, Math.Max(1, page), Math.Clamp(pageSize, 1, 100), ct));

    [HttpPatch("{id:long}")]
    public async Task<IActionResult> Decide(long id, [FromBody] DecideExpertVerificationDto dto, CancellationToken ct)
    {
        await _service.DecideExpertVerificationAsync(CurrentUserId, id, new DecideExpertVerificationRequest(dto.Approve, dto.Comment), ct);
        return NoContent();
    }
}
