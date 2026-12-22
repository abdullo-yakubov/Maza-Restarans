using System.Security.Claims;
using Maza.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record AssignManagerDto(Guid UserId);
public record UpdateVenueDto(string? Name, string? Description, string? Status);
public record SecretGuestVerifyDto(string? Notes);

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/v1/admin/venues")]
public class AdminVenuesController : ControllerBase
{
    private readonly AdminService _service;

    public AdminVenuesController(AdminService service)
    {
        _service = service;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetVenues([FromQuery] string? status, [FromQuery] bool? verified,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await _service.GetVenuesAsync(status, verified, Math.Max(1, page), Math.Clamp(pageSize, 1, 100), ct));

    [HttpPost("{id:guid}/verify")]
    public async Task<IActionResult> Verify(Guid id, CancellationToken ct)
    {
        await _service.SetVenueVerifiedAsync(CurrentUserId, id, true, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/unverify")]
    public async Task<IActionResult> Unverify(Guid id, CancellationToken ct)
    {
        await _service.SetVenueVerifiedAsync(CurrentUserId, id, false, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/secret-guest-verify")]
    public async Task<IActionResult> SecretGuestVerify(Guid id, [FromBody] SecretGuestVerifyDto dto, CancellationToken ct)
    {
        await _service.SetSecretGuestVerifiedAsync(CurrentUserId, id, dto.Notes, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/assign-manager")]
    public async Task<IActionResult> AssignManager(Guid id, [FromBody] AssignManagerDto dto, CancellationToken ct)
    {
        await _service.AssignManagerAsync(CurrentUserId, id, dto.UserId, ct);
        return NoContent();
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateVenue(Guid id, [FromBody] UpdateVenueDto dto, CancellationToken ct)
    {
        await _service.UpdateVenueAsync(CurrentUserId, id, new UpdateVenueRequest(dto.Name, dto.Description, dto.Status), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteVenue(Guid id, CancellationToken ct)
    {
        await _service.DeleteVenueAsync(CurrentUserId, id, ct);
        return NoContent();
    }
}
