using Maza.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maza.Api.Controllers;

public record DictionaryItemRequestDto(string? Code, string NameRu, string NameTj, string NameEn, string? Extra);

[ApiController]
[Authorize(Policy = "ContentManagement")]
[Route("api/v1/admin/dictionaries/{type}")]
public class AdminDictionariesController : ControllerBase
{
    private readonly AdminService _service;

    public AdminDictionariesController(AdminService service)
    {
        _service = service;
    }

    private static bool TryParseType(string type, out DictionaryType result)
        => Enum.TryParse(type, ignoreCase: true, out result);

    [HttpGet]
    public async Task<IActionResult> GetAll(string type, CancellationToken ct)
    {
        if (!TryParseType(type, out var dictType)) return NotFound();
        return Ok(await _service.GetDictionaryAsync(dictType, ct));
    }

    [HttpPost]
    public async Task<IActionResult> Create(string type, [FromBody] DictionaryItemRequestDto dto, CancellationToken ct)
    {
        if (!TryParseType(type, out var dictType)) return NotFound();
        var result = await _service.CreateDictionaryItemAsync(dictType, new UpsertDictionaryItemRequest(dto.Code, dto.NameRu, dto.NameTj, dto.NameEn, dto.Extra), ct);
        return CreatedAtAction(nameof(GetAll), new { type }, result);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(string type, long id, [FromBody] DictionaryItemRequestDto dto, CancellationToken ct)
    {
        if (!TryParseType(type, out var dictType)) return NotFound();
        await _service.UpdateDictionaryItemAsync(dictType, id, new UpsertDictionaryItemRequest(dto.Code, dto.NameRu, dto.NameTj, dto.NameEn, dto.Extra), ct);
        return NoContent();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(string type, long id, CancellationToken ct)
    {
        if (!TryParseType(type, out var dictType)) return NotFound();
        await _service.DeleteDictionaryItemAsync(dictType, id, ct);
        return NoContent();
    }
}
