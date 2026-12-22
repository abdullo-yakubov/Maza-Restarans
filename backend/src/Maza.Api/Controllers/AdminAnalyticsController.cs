using Maza.Application.Analytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maza.Api.Controllers;

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/v1/admin/analytics")]
public class AdminAnalyticsController : ControllerBase
{
    private readonly AnalyticsService _service;

    public AdminAnalyticsController(AnalyticsService service)
    {
        _service = service;
    }

    [HttpGet("funnel")]
    public async Task<IActionResult> GetFunnel(
        [FromQuery] string? steps, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct)
    {
        var toDate = to ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var fromDate = from ?? toDate.AddDays(-30);
        var stepList = steps?.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        return Ok(await _service.GetFunnelAsync(stepList, fromDate, toDate, ct));
    }

    [HttpGet("overview")]
    public async Task<IActionResult> GetOverview([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct)
    {
        var toDate = to ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var fromDate = from ?? toDate.AddDays(-30);

        return Ok(await _service.GetOverviewAsync(fromDate, toDate, ct));
    }
}
