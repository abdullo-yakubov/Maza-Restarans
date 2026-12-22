using System.Security.Claims;
using Maza.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record UpdateUserDto(string[]? Roles, string? Status);
public record MakeExpertDto(bool IsExpert);

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/v1/admin/users")]
public class AdminUsersController : ControllerBase
{
    private readonly AdminService _service;

    public AdminUsersController(AdminService service)
    {
        _service = service;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetUsers([FromQuery] string? phone, [FromQuery] string? role, [FromQuery] string? status,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await _service.GetUsersAsync(phone, role, status, Math.Max(1, page), Math.Clamp(pageSize, 1, 100), ct));

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserDto dto, CancellationToken ct)
    {
        await _service.UpdateUserAsync(CurrentUserId, id, new UpdateUserRequest(dto.Roles, dto.Status), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/make-expert")]
    public async Task<IActionResult> MakeExpert(Guid id, [FromBody] MakeExpertDto dto, CancellationToken ct)
    {
        await _service.SetExpertAsync(CurrentUserId, id, dto.IsExpert, ct);
        return NoContent();
    }
}
