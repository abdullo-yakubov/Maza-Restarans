using Maza.Domain.Identity;

namespace Maza.Application.Auth;

public record AccessTokenResult(string Token, int ExpiresInSeconds);
public record RefreshTokenResult(string Token, string TokenHash, DateTimeOffset ExpiresAt);

public interface ITokenService
{
    AccessTokenResult CreateAccessToken(User user, IEnumerable<string> roles);
    RefreshTokenResult CreateRefreshToken();
    string HashRefreshToken(string rawToken);
}
