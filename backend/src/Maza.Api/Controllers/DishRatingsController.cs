using System.Security.Claims;
using Maza.Application.DishRatings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record RateDishDto(short Rating);

[ApiController]
public class DishRatingsController : ControllerBase
{
    private readonly IDishRatingRepository _repository;

    public DishRatingsController(IDishRatingRepository repository)
    {
        _repository = repository;
    }

    private Guid? CurrentUserIdOrNull
    {
        get
        {
            var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            return sub is null ? null : Guid.Parse(sub);
        }
    }

    [HttpGet("api/v1/venues/{venueId:guid}/dish-ratings")]
    public async Task<IActionResult> GetForVenue(Guid venueId, CancellationToken ct)
    {
        var result = await _repository.GetForVenueAsync(venueId, CurrentUserIdOrNull, ct);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("api/v1/venues/{venueId:guid}/dishes/{dishId:long}/rating")]
    public async Task<IActionResult> Rate(Guid venueId, long dishId, [FromBody] RateDishDto dto, CancellationToken ct)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
        {
            return ValidationProblem("rating must be between 1 and 5");
        }

        var result = await _repository.RateAsync(CurrentUserIdOrNull!.Value, venueId, dishId, dto.Rating, ct);
        return Ok(result);
    }
}
