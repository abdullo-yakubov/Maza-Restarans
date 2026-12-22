using System.Security.Claims;
using Maza.Application.Follows;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

[ApiController]
[Authorize(Policy = "User")]
[Route("api/v1")]
public class FollowsController : ControllerBase
{
    private readonly IFollowsRepository _repository;

    public FollowsController(IFollowsRepository repository)
    {
        _repository = repository;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("users/{id:guid}/follow")]
    public async Task<IActionResult> Follow(Guid id, CancellationToken ct)
    {
        if (id == CurrentUserId)
        {
            return BadRequest(new { error = "follow.self_not_allowed" });
        }

        var ok = await _repository.FollowAsync(CurrentUserId, id, ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("users/{id:guid}/follow")]
    public async Task<IActionResult> Unfollow(Guid id, CancellationToken ct)
    {
        await _repository.UnfollowAsync(CurrentUserId, id, ct);
        return NoContent();
    }

    [HttpGet("users/me/following")]
    public async Task<IActionResult> GetFollowing(CancellationToken ct)
        => Ok(await _repository.GetFollowingAsync(CurrentUserId, ct));
}
