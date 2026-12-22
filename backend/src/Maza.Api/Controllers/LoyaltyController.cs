using System.Security.Claims;
using Maza.Application.Loyalty;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record ScanReceiptDto(string QrOrReceipt, Guid VenueId);

[ApiController]
[Authorize(Policy = "User")]
[Route("api/v1/loyalty")]
public class LoyaltyController : ControllerBase
{
    private readonly LoyaltyService _service;

    public LoyaltyController(LoyaltyService service)
    {
        _service = service;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("me")]
    public async Task<IActionResult> GetMyAccount(CancellationToken ct)
        => Ok(await _service.GetAccountAsync(CurrentUserId, ct));

    [HttpPost("scan")]
    public async Task<IActionResult> Scan([FromBody] ScanReceiptDto dto, CancellationToken ct)
        => Ok(await _service.ScanAsync(CurrentUserId, new ScanReceiptRequest(dto.QrOrReceipt, dto.VenueId), ct));
}
