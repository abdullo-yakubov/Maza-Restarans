using System.Security.Claims;
using Maza.Api.Infrastructure;
using Maza.Application.Common;
using Maza.Application.Feed;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

/// <summary>
/// Vertical short-video discovery feed (Stage 3 of the roadmap): sources clips from
/// venue_media and review_media (type == "video") — no dedicated feed table exists or is needed,
/// this is a read projection over existing media rows.
/// </summary>
[ApiController]
[Route("api/v1/feed")]
[EnableRateLimiting("PublicApi")]
public class FeedController : ControllerBase
{
    private readonly FeedService _service;
    private readonly IAnalyticsTracker _analyticsTracker;

    public FeedController(FeedService service, IAnalyticsTracker analyticsTracker)
    {
        _service = service;
        _analyticsTracker = analyticsTracker;
    }

    private Guid? CurrentUserIdOrNull
    {
        get
        {
            var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            return sub is not null && Guid.TryParse(sub, out var parsed) ? parsed : null;
        }
    }

    [HttpGet("videos")]
    public async Task<ActionResult<FeedPageResult>> GetVideos([FromQuery] string? cursor, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        pageSize = Math.Clamp(pageSize, 1, 50);
        var result = await _service.GetVideoFeedAsync(cursor, pageSize, ct);
        return Ok(result);
    }

    /// <summary>
    /// Nice-to-have view counter: reuses the existing fire-and-forget IAnalyticsTracker
    /// (eventType "feed_view") rather than inventing new storage. Not awaited beyond enqueue.
    /// </summary>
    [HttpPost("videos/{id}/view")]
    public ActionResult TrackView(string id, CancellationToken ct)
    {
        _analyticsTracker.Track(AnalyticsEventTypes.FeedView, HttpContext.GetAnalyticsSessionId(), CurrentUserIdOrNull, null, id);
        return Accepted();
    }
}
