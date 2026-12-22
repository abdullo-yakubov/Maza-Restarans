using System.Security.Claims;
using Maza.Api.Contracts.Users;
using Maza.Application.Gamification;
using Maza.Application.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/users/me")]
public class UsersController : ControllerBase
{
    private readonly UserProfileService _service;
    private readonly IGamificationRepository _gamification;

    public UsersController(UserProfileService service, IGamificationRepository gamification)
    {
        _service = service;
        _gamification = gamification;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<MeResponse>> GetMe(CancellationToken ct)
    {
        var user = await _service.GetProfileAsync(CurrentUserId, ct);
        return Ok(new MeResponse(user.Id, user.Phone, user.Email, user.Nickname, user.AvatarUrl,
            user.Level, user.IsExpert, user.Locale, user.Theme, user.DefaultCityId, user.Status));
    }

    [HttpPatch]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateMeDto dto, CancellationToken ct)
    {
        await _service.UpdateProfileAsync(CurrentUserId, new UpdateProfileRequest(dto.Nickname, dto.AvatarUrl, dto.Locale, dto.Theme, dto.DefaultCityId), ct);
        return NoContent();
    }

    [HttpGet("preferences")]
    public async Task<ActionResult<PreferencesDto>> GetPreferences(CancellationToken ct)
    {
        var prefs = await _service.GetPreferencesAsync(CurrentUserId, ct);
        if (prefs is null)
        {
            return Ok(new PreferencesDto(Array.Empty<long>(), null, null, null, Array.Empty<string>()));
        }
        return Ok(new PreferencesDto(prefs.CuisineIds, prefs.SpicyLevel, prefs.BudgetMin, prefs.BudgetMax, prefs.Allergies));
    }

    [HttpPut("preferences")]
    public async Task<IActionResult> UpdatePreferences([FromBody] PreferencesDto dto, CancellationToken ct)
    {
        await _service.UpsertPreferencesAsync(CurrentUserId,
            new UpsertPreferencesRequest(dto.CuisineIds, dto.SpicyLevel, dto.BudgetMin, dto.BudgetMax, dto.Allergies), ct);
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteMe(CancellationToken ct)
    {
        await _service.DeleteAccountAsync(CurrentUserId, ct);
        return NoContent();
    }

    [HttpPost("expert-verification")]
    public async Task<IActionResult> SubmitExpertVerification([FromBody] SubmitExpertVerificationDto dto, CancellationToken ct)
    {
        var result = await _service.SubmitExpertVerificationAsync(CurrentUserId, new SubmitExpertVerificationRequest(dto.Comment, dto.DocumentsUrl), ct);
        return Ok(result);
    }

    [HttpGet("expert-verification")]
    public async Task<IActionResult> GetExpertVerificationStatus(CancellationToken ct)
        => Ok(await _service.GetMyLatestExpertVerificationAsync(CurrentUserId, ct));

    [HttpGet("passport")]
    public async Task<IActionResult> GetPassport(CancellationToken ct)
        => Ok(await _gamification.GetPassportAsync(CurrentUserId, ct));
}
