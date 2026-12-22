using Maza.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maza.Api.Controllers;

public record BannerRequestDto(string ImageUrl, string? Link, string Placement, bool IsActive, DateTimeOffset? StartsAt, DateTimeOffset? EndsAt);

[ApiController]
[Authorize(Policy = "ContentManagement")]
[Route("api/v1/admin/banners")]
public class AdminBannersController : ControllerBase
{
    private readonly AdminService _service;

    public AdminBannersController(AdminService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await _service.GetBannersAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BannerRequestDto dto, CancellationToken ct)
    {
        var result = await _service.CreateBannerAsync(new UpsertBannerRequest(dto.ImageUrl, dto.Link, dto.Placement, dto.IsActive, dto.StartsAt, dto.EndsAt), ct);
        return CreatedAtAction(nameof(GetAll), result);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] BannerRequestDto dto, CancellationToken ct)
    {
        await _service.UpdateBannerAsync(id, new UpsertBannerRequest(dto.ImageUrl, dto.Link, dto.Placement, dto.IsActive, dto.StartsAt, dto.EndsAt), ct);
        return NoContent();
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        await _service.DeleteBannerAsync(id, ct);
        return NoContent();
    }
}
