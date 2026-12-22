using System.Security.Claims;
using Maza.Application.GiftCertificates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record CreateGiftCertificateDto(string RecipientPhone, int Amount);

[ApiController]
[Authorize(Policy = "User")]
[Route("api/v1/gift-certificates")]
public class GiftCertificatesController : ControllerBase
{
    private readonly IGiftCertificateRepository _repository;

    public GiftCertificatesController(IGiftCertificateRepository repository)
    {
        _repository = repository;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGiftCertificateDto dto, CancellationToken ct)
        => Ok(await _repository.CreateAsync(CurrentUserId, new CreateGiftCertificateRequest(dto.RecipientPhone, dto.Amount), ct));

    [HttpGet("me")]
    public async Task<IActionResult> GetMine(CancellationToken ct)
        => Ok(await _repository.GetMyCertificatesAsync(CurrentUserId, ct));
}
