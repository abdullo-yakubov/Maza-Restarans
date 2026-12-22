using Maza.Application.Auth;

namespace Maza.Api.Contracts.Auth;

public record OtpRequestDto(string Phone);
public record OtpVerifyDto(string Phone, string Code);

/// <summary>
/// Existing OAuth login request shape (IdToken) used unchanged by Google/Apple. Telegram does not
/// issue an idToken string — it posts the fields captured in <see cref="Telegram"/> instead (see
/// <see cref="Maza.Application.Auth.TelegramPayload"/>), so that field is optional and only
/// populated for provider == "telegram".
/// </summary>
public record OAuthLoginDto(string? IdToken, TelegramPayload? Telegram = null);

public record AuthUserResponse(Guid Id, string Nickname, short Level, string Locale, bool IsNew);
public record TokenResponse(string AccessToken, int ExpiresIn, AuthUserResponse User);
