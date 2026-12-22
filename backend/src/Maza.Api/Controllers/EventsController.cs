using Maza.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Maza.Api.Controllers;

public record TrackEventDto(Guid VenueId, string Type);

[ApiController]
[Route("api/v1/events")]
[EnableRateLimiting("PublicApi")]
public class EventsController : ControllerBase
{
    private static readonly HashSet<string> AllowedTypes = new() { "view", "call", "route", "click" };

    private readonly IEventTracker _tracker;

    public EventsController(IEventTracker tracker)
    {
        _tracker = tracker;
    }

    [HttpPost]
    public IActionResult Track([FromBody] TrackEventDto dto)
    {
        if (!AllowedTypes.Contains(dto.Type))
        {
            return BadRequest();
        }
        _tracker.Track(dto.VenueId, dto.Type);
        return Accepted();
    }
}
