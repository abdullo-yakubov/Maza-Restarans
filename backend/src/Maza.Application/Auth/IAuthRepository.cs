using Maza.Domain.Identity;

namespace Maza.Application.Auth;

public record RefreshTokenInfo(long Id, Guid UserId, DateTimeOffset ExpiresAt, DateTimeOffset? RevokedAt);

public interface IAuthRepository
{
    Task<User?> FindByIdAsync(Guid userId, CancellationToken ct = default);
    Task<User?> FindByPhoneAsync(string phone, CancellationToken ct = default);
    Task<User?> FindByProviderAsync(string provider, string providerUid, CancellationToken ct = default);
    Task<User> CreateUserWithPhoneAsync(string phone, CancellationToken ct = default);
    Task<User> CreateUserWithProviderAsync(string provider, string providerUid, string? email, string? displayName, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetUserRoleCodesAsync(Guid userId, CancellationToken ct = default);

    Task SaveRefreshTokenAsync(Guid userId, string tokenHash, DateTimeOffset expiresAt, string? deviceInfo, CancellationToken ct = default);
    Task<RefreshTokenInfo?> FindRefreshTokenByHashAsync(string tokenHash, CancellationToken ct = default);
    Task RevokeRefreshTokenAsync(long refreshTokenId, CancellationToken ct = default);
    Task RevokeAllRefreshTokensForUserAsync(Guid userId, CancellationToken ct = default);
}
