using System.Security.Claims;
using Maza.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record UpdateSubscriptionDto(string Plan, string Status, DateTimeOffset? ExpiresAt);
public record UpdateCampaignStatusDto(string Status);

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/v1/admin")]
public class AdminBillingController : ControllerBase
{
    private readonly AdminService _service;

    public AdminBillingController(AdminService service)
    {
        _service = service;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("billing/subscriptions")]
    public async Task<IActionResult> GetSubscriptions([FromQuery] string? plan, [FromQuery] string? status,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await _service.GetSubscriptionsAsync(plan, status, Math.Max(1, page), Math.Clamp(pageSize, 1, 100), ct));

    [HttpPatch("billing/subscriptions/{id:long}")]
    public async Task<IActionResult> UpdateSubscription(long id, [FromBody] UpdateSubscriptionDto dto, CancellationToken ct)
    {
        await _service.UpdateSubscriptionAsync(CurrentUserId, id, new UpdateSubscriptionRequest(dto.Plan, dto.Status, dto.ExpiresAt), ct);
        return NoContent();
    }

    [HttpGet("campaigns")]
    public async Task<IActionResult> GetCampaigns([FromQuery] string? status,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await _service.GetCampaignsAsync(status, Math.Max(1, page), Math.Clamp(pageSize, 1, 100), ct));

    [HttpPatch("campaigns/{id:long}")]
    public async Task<IActionResult> UpdateCampaignStatus(long id, [FromBody] UpdateCampaignStatusDto dto, CancellationToken ct)
    {
        await _service.UpdateCampaignStatusAsync(CurrentUserId, id, new UpdateCampaignStatusRequest(dto.Status), ct);
        return NoContent();
    }
}
