using Maza.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maza.Api.Controllers;

public record UpsertTranslationDto(string EntityType, string EntityId, string Field, string Locale, string Value);

[ApiController]
[Authorize(Policy = "ContentManagement")]
[Route("api/v1/admin/translations")]
public class AdminTranslationsController : ControllerBase
{
    private readonly AdminService _service;

    public AdminTranslationsController(AdminService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetTranslations([FromQuery] string? entityType, [FromQuery] string? entityId, CancellationToken ct)
        => Ok(await _service.GetTranslationsAsync(entityType, entityId, ct));

    [HttpPut]
    public async Task<IActionResult> Upsert([FromBody] UpsertTranslationDto dto, CancellationToken ct)
        => Ok(await _service.UpsertTranslationAsync(new UpsertTranslationRequest(dto.EntityType, dto.EntityId, dto.Field, dto.Locale, dto.Value), ct));

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _service.DeleteTranslationAsync(id, ct);
        return NoContent();
    }
}
