using System.Security.Claims;
using Maza.Application.Favorites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

[ApiController]
[Authorize]
public class FavoritesController : ControllerBase
{
    private readonly IFavoriteRepository _repository;

    public FavoritesController(IFavoriteRepository repository)
    {
        _repository = repository;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("api/v1/venues/{venueId:guid}/favorite")]
    public async Task<IActionResult> Add(Guid venueId, CancellationToken ct)
    {
        var favorited = await _repository.ToggleAsync(CurrentUserId, venueId, ct);
        return Ok(new { favorited });
    }

    [HttpDelete("api/v1/venues/{venueId:guid}/favorite")]
    public async Task<IActionResult> Remove(Guid venueId, CancellationToken ct)
    {
        var favorited = await _repository.ToggleAsync(CurrentUserId, venueId, ct);
        return Ok(new { favorited });
    }

    [HttpGet("api/v1/users/me/favorites")]
    public async Task<IActionResult> GetMyFavorites([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await _repository.GetMyFavoritesAsync(CurrentUserId, Math.Max(1, page), Math.Clamp(pageSize, 1, 50), ct);
        return Ok(result);
    }
}
