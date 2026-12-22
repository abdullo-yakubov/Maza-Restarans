using Maza.Application.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Maza.Api.Controllers;

[ApiController]
[Authorize(Policy = "Admin")]
[Route("api/v1/admin/audit-log")]
public class AdminAuditLogController : ControllerBase
{
    private readonly AdminService _service;

    public AdminAuditLogController(AdminService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAuditLog([FromQuery] Guid? actorId, [FromQuery] string? entityType,
        [FromQuery] DateOnly? from, [FromQuery] DateOnly? to,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
        => Ok(await _service.GetAuditLogAsync(actorId, entityType, from, to, Math.Max(1, page), Math.Clamp(pageSize, 1, 200), ct));
}
