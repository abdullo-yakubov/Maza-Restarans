using Maza.Application.Admin;
using Microsoft.AspNetCore.Mvc;

namespace Maza.Api.Controllers;

[ApiController]
[Route("api/v1/feature-flags")]
public class FeatureFlagsController : ControllerBase
{
    private readonly AdminService _service;

    public FeatureFlagsController(AdminService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetEnabledFlags(CancellationToken ct)
    {
        var flags = await _service.GetFeatureFlagsAsync(ct);
        return Ok(flags.Where(f => f.IsEnabled).Select(f => f.Key));
    }
}
