using System.Security.Claims;
using Maza.Application.Venues;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record CreateFilterPresetDto(string Name, string FiltersJson);

[ApiController]
[Authorize]
[Route("api/v1/filter-presets")]
public class FilterPresetsController : ControllerBase
{
    private readonly IFilterPresetRepository _repository;

    public FilterPresetsController(IFilterPresetRepository repository)
    {
        _repository = repository;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetMy(CancellationToken ct)
        => Ok(await _repository.GetMyPresetsAsync(CurrentUserId, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFilterPresetDto dto, CancellationToken ct)
        => Ok(await _repository.CreatePresetAsync(CurrentUserId, dto.Name, dto.FiltersJson, ct));

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _repository.DeletePresetAsync(CurrentUserId, id, ct);
        return NoContent();
    }
}
