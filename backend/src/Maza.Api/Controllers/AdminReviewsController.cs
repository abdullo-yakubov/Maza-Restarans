using System.Security.Claims;
using Maza.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record UpdateReviewStatusDto(string Status);

[ApiController]
[Authorize(Policy = "ModerationAccess")]
[Route("api/v1/admin/reviews")]
public class AdminReviewsController : ControllerBase
{
    private readonly AdminService _service;

    public AdminReviewsController(AdminService service)
    {
        _service = service;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetReviews([FromQuery] string? status, [FromQuery] Guid? venueId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await _service.GetReviewsAsync(status, venueId, Math.Max(1, page), Math.Clamp(pageSize, 1, 100), ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteReview(Guid id, CancellationToken ct)
    {
        await _service.DeleteReviewAsync(CurrentUserId, id, ct);
        return NoContent();
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateReviewStatusDto dto, CancellationToken ct)
    {
        await _service.UpdateReviewStatusAsync(CurrentUserId, id, dto.Status, ct);
        return NoContent();
    }
}
