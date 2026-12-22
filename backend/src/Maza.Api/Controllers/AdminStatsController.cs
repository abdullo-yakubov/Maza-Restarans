using Maza.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maza.Api.Controllers;

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/v1/admin/stats")]
public class AdminStatsController : ControllerBase
{
    private readonly AdminService _service;

    public AdminStatsController(AdminService service)
    {
        _service = service;
    }

    [HttpGet("overview")]
    public async Task<IActionResult> Overview([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct)
    {
        var toDate = to ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var fromDate = from ?? toDate.AddDays(-30);
        return Ok(await _service.GetStatsOverviewAsync(fromDate, toDate, ct));
    }
}
