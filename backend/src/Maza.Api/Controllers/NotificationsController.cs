using System.Security.Claims;
using Maza.Application.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record RegisterPushTokenDto(string Token, string Platform);

[ApiController]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationRepository _repository;

    public NotificationsController(INotificationRepository repository)
    {
        _repository = repository;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("api/v1/notifications")]
    public async Task<IActionResult> GetMy([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await _repository.GetMyNotificationsAsync(CurrentUserId, Math.Max(1, page), Math.Clamp(pageSize, 1, 50), ct));

    [HttpPost("api/v1/notifications/{id:long}/read")]
    public async Task<IActionResult> MarkRead(long id, CancellationToken ct)
    {
        await _repository.MarkReadAsync(CurrentUserId, id, ct);
        return NoContent();
    }

    [HttpPost("api/v1/push-tokens")]
    public async Task<IActionResult> RegisterPushToken([FromBody] RegisterPushTokenDto dto, CancellationToken ct)
    {
        await _repository.RegisterPushTokenAsync(CurrentUserId, dto.Token, dto.Platform, ct);
        return NoContent();
    }
}
