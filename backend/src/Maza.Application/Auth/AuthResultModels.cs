namespace Maza.Application.Auth;

public record AuthUserDto(Guid Id, string Nickname, short Level, string Locale, bool IsNew);

public record AuthTokensResult(string AccessToken, string RefreshToken, int ExpiresIn, AuthUserDto User);
