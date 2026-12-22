using System.Security.Claims;
using FluentValidation;
using Maza.Api.Contracts.Reviews;
using Maza.Api.Infrastructure;
using Maza.Application.Common;
using Maza.Application.Reviews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

[ApiController]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly ReviewService _service;
    private readonly IValidator<CreateReviewDto> _createValidator;
    private readonly IAnalyticsTracker _analyticsTracker;

    public ReviewsController(ReviewService service, IValidator<CreateReviewDto> createValidator, IAnalyticsTracker analyticsTracker)
    {
        _service = service;
        _createValidator = createValidator;
        _analyticsTracker = analyticsTracker;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("api/v1/users/me/reviews")]
    public async Task<IActionResult> GetMyReviews([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await _service.GetMyReviewsAsync(CurrentUserId, Math.Max(1, page), Math.Clamp(pageSize, 1, 50), ct);
        return Ok(new { totalCount = result.TotalCount, page, pageSize, items = result.Items });
    }

    [HttpPost("api/v1/venues/{venueId:guid}/reviews")]
    public async Task<ActionResult<ReviewCreatedDto>> Create(Guid venueId, [FromBody] CreateReviewDto dto, CancellationToken ct)
    {
        await _createValidator.ValidateAndThrowAsync(dto, ct);

        var request = new CreateReviewRequest(
            dto.Ratings.ToDomain(), dto.Text, dto.Purpose, dto.Tags ?? Array.Empty<string>(), dto.Geo.ToDomain(), dto.MediaIds ?? Array.Empty<Guid>());

        var result = await _service.CreateReviewAsync(venueId, CurrentUserId, request, ct);
        _analyticsTracker.Track(AnalyticsEventTypes.Review, HttpContext.GetAnalyticsSessionId(), CurrentUserId, venueId);
        return CreatedAtAction(nameof(Create), new { venueId }, result);
    }

    [HttpPatch("api/v1/reviews/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReviewDto dto, CancellationToken ct)
    {
        var request = new UpdateReviewRequest(dto.Ratings?.ToDomain(), dto.Text, dto.Tags);
        await _service.UpdateReviewAsync(id, CurrentUserId, request, ct);
        return NoContent();
    }

    [HttpDelete("api/v1/reviews/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteReviewAsync(id, CurrentUserId, ct);
        return NoContent();
    }

    [HttpPost("api/v1/reviews/{id:guid}/like")]
    public async Task<ActionResult<LikeToggleResult>> Like(Guid id, CancellationToken ct)
    {
        var result = await _service.ToggleLikeAsync(id, CurrentUserId, ct);
        return Ok(result);
    }

    [HttpDelete("api/v1/reviews/{id:guid}/like")]
    public async Task<ActionResult<LikeToggleResult>> Unlike(Guid id, CancellationToken ct)
    {
        var result = await _service.ToggleLikeAsync(id, CurrentUserId, ct);
        return Ok(result);
    }

    [HttpPost("api/v1/reviews/{id:guid}/report")]
    public async Task<IActionResult> Report(Guid id, [FromBody] ReportReviewDto dto, CancellationToken ct)
    {
        await _service.ReportReviewAsync(id, CurrentUserId, dto.Reason, ct);
        return Accepted();
    }

    [HttpPost("api/v1/reviews/{id:guid}/reply")]
    [Authorize(Policy = "VenueManager")]
    public async Task<IActionResult> Reply(Guid id, [FromBody] ReplyReviewDto dto, CancellationToken ct)
    {
        await _service.ReplyToReviewAsync(id, CurrentUserId, dto.Text, ct);
        return NoContent();
    }
}
