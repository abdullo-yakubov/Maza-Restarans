using FluentValidation;
using Maza.Api.Contracts.Auth;
using Maza.Application.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Maza.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private const string RefreshCookieName = "maza_refresh_token";

    private readonly AuthService _authService;
    private readonly IValidator<OtpRequestDto> _otpRequestValidator;
    private readonly IValidator<OtpVerifyDto> _otpVerifyValidator;

    public AuthController(AuthService authService, IValidator<OtpRequestDto> otpRequestValidator, IValidator<OtpVerifyDto> otpVerifyValidator)
    {
        _authService = authService;
        _otpRequestValidator = otpRequestValidator;
        _otpVerifyValidator = otpVerifyValidator;
    }

    [HttpPost("otp/request")]
    public async Task<IActionResult> RequestOtp([FromBody] OtpRequestDto dto, CancellationToken ct)
    {
        await _otpRequestValidator.ValidateAndThrowAsync(dto, ct);
        var ttl = await _authService.RequestOtpAsync(dto.Phone, ct);
        return AcceptedAtAction(nameof(RequestOtp), new { ttlSeconds = ttl }, new { ttlSeconds = ttl });
    }

    [HttpPost("otp/verify")]
    public async Task<ActionResult<TokenResponse>> VerifyOtp([FromBody] OtpVerifyDto dto, CancellationToken ct)
    {
        await _otpVerifyValidator.ValidateAndThrowAsync(dto, ct);
        var result = await _authService.VerifyOtpAsync(dto.Phone, dto.Code, Request.Headers.UserAgent, ct);
        return Ok(BuildResponse(result));
    }

    [HttpPost("oauth/{provider}")]
    public async Task<ActionResult<TokenResponse>> OAuthLogin(string provider, [FromBody] OAuthLoginDto dto, CancellationToken ct)
    {
        // Google/Apple send a real idToken string. Telegram's Login Widget instead posts the
        // discrete fields captured in dto.Telegram — TelegramOAuthProvider expects that payload
        // JSON-serialized in place of idToken, so we bridge the two shapes here rather than
        // changing the shared IOAuthProvider.ValidateAsync(string) contract used by every provider.
        var idToken = dto.IdToken
            ?? (dto.Telegram is not null ? System.Text.Json.JsonSerializer.Serialize(dto.Telegram) : null)
            ?? throw new AuthException(AuthErrorCode.OAuthInvalidToken, "Request must include either idToken or telegram payload.");

        var result = await _authService.OAuthLoginAsync(provider, idToken, Request.Headers.UserAgent, ct);
        return Ok(BuildResponse(result));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<TokenResponse>> Refresh(CancellationToken ct)
    {
        var rawToken = Request.Cookies[RefreshCookieName];
        if (string.IsNullOrEmpty(rawToken))
        {
            throw new AuthException(AuthErrorCode.TokenInvalid, "Refresh token cookie is missing.");
        }

        var result = await _authService.RefreshAsync(rawToken, Request.Headers.UserAgent, ct);
        return Ok(BuildResponse(result));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var rawToken = Request.Cookies[RefreshCookieName];
        if (!string.IsNullOrEmpty(rawToken))
        {
            await _authService.LogoutAsync(rawToken, ct);
        }
        Response.Cookies.Delete(RefreshCookieName);
        return NoContent();
    }

    private TokenResponse BuildResponse(AuthTokensResult result)
    {
        Response.Cookies.Append(RefreshCookieName, result.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(30),
            Path = "/api/v1/auth",
        });

        return new TokenResponse(
            result.AccessToken,
            result.ExpiresIn,
            new AuthUserResponse(result.User.Id, result.User.Nickname, result.User.Level, result.User.Locale, result.User.IsNew));
    }
}
