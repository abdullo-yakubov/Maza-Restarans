using Maza.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maza.Api.Controllers;

public record UpsertFeatureFlagDto(string Key, bool IsEnabled, string? Description);

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/v1/admin/feature-flags")]
public class AdminFeatureFlagsController : ControllerBase
{
    private readonly AdminService _service;

    public AdminFeatureFlagsController(AdminService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetFlags(CancellationToken ct)
        => Ok(await _service.GetFeatureFlagsAsync(ct));

    [HttpPut]
    public async Task<IActionResult> Upsert([FromBody] UpsertFeatureFlagDto dto, CancellationToken ct)
        => Ok(await _service.UpsertFeatureFlagAsync(new UpsertFeatureFlagRequest(dto.Key, dto.IsEnabled, dto.Description), ct));

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _service.DeleteFeatureFlagAsync(id, ct);
        return NoContent();
    }
}
