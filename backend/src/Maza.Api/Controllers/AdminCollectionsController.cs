using Maza.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maza.Api.Controllers;

public record CollectionRequestDto(string NameRu, string NameTj, string NameEn, string Type, bool IsPublished);
public record CollectionItemRequestDto(Guid VenueId);

[ApiController]
[Authorize(Policy = "ContentManagement")]
[Route("api/v1/admin/collections")]
public class AdminCollectionsController : ControllerBase
{
    private readonly AdminService _service;

    public AdminCollectionsController(AdminService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await _service.GetCollectionsAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CollectionRequestDto dto, CancellationToken ct)
    {
        var result = await _service.CreateCollectionAsync(new UpsertCollectionRequest(dto.NameRu, dto.NameTj, dto.NameEn, dto.Type, dto.IsPublished), ct);
        return CreatedAtAction(nameof(GetAll), result);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] CollectionRequestDto dto, CancellationToken ct)
    {
        await _service.UpdateCollectionAsync(id, new UpsertCollectionRequest(dto.NameRu, dto.NameTj, dto.NameEn, dto.Type, dto.IsPublished), ct);
        return NoContent();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _service.DeleteCollectionAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:long}/items")]
    public async Task<IActionResult> AddItem(long id, [FromBody] CollectionItemRequestDto dto, CancellationToken ct)
    {
        await _service.AddCollectionItemAsync(id, dto.VenueId, ct);
        return NoContent();
    }

    [HttpDelete("{id:long}/items/{venueId:guid}")]
    public async Task<IActionResult> RemoveItem(long id, Guid venueId, CancellationToken ct)
    {
        await _service.RemoveCollectionItemAsync(id, venueId, ct);
        return NoContent();
    }
}
