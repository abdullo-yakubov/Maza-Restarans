using Maza.Application.Auth;
using Maza.Domain.Identity;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Auth;

public class AuthRepository : IAuthRepository
{
    private readonly MazaDbContext _db;

    public AuthRepository(MazaDbContext db)
    {
        _db = db;
    }

    public Task<User?> FindByIdAsync(Guid userId, CancellationToken ct = default)
        => _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);

    public Task<User?> FindByPhoneAsync(string phone, CancellationToken ct = default)
        => _db.Users.FirstOrDefaultAsync(u => u.Phone == phone, ct);

    public Task<User?> FindByProviderAsync(string provider, string providerUid, CancellationToken ct = default)
        => _db.Users
            .Join(_db.UserAuthMethods.Where(m => m.Provider == provider && m.ProviderUid == providerUid),
                u => u.Id, m => m.UserId, (u, m) => u)
            .FirstOrDefaultAsync(ct);

    public async Task<User> CreateUserWithPhoneAsync(string phone, CancellationToken ct = default)
    {
        var user = new User
        {
            Phone = phone,
            Nickname = $"user_{Guid.NewGuid().ToString()[..8]}",
            Status = "active",
        };
        user.AuthMethods.Add(new UserAuthMethod { Provider = "phone", ProviderUid = phone });

        var userRole = await _db.Roles.FirstAsync(r => r.Code == "User", ct);
        user.UserRoles.Add(new UserRole { RoleId = userRole.Id });

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
        return user;
    }

    public async Task<User> CreateUserWithProviderAsync(string provider, string providerUid, string? email, string? displayName, CancellationToken ct = default)
    {
        var uniqueSuffix = Guid.NewGuid().ToString("N")[..15];
        var user = new User
        {
            Phone = $"o_{uniqueSuffix}",
            Email = email,
            Nickname = displayName ?? $"user_{Guid.NewGuid().ToString()[..8]}",
            Status = "active",
        };
        user.AuthMethods.Add(new UserAuthMethod { Provider = provider, ProviderUid = providerUid });

        var userRole = await _db.Roles.FirstAsync(r => r.Code == "User", ct);
        user.UserRoles.Add(new UserRole { RoleId = userRole.Id });

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
        return user;
    }

    public async Task<IReadOnlyList<string>> GetUserRoleCodesAsync(Guid userId, CancellationToken ct = default)
        => await _db.UserRoles.Where(ur => ur.UserId == userId)
            .Join(_db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Code)
            .ToListAsync(ct);

    public async Task SaveRefreshTokenAsync(Guid userId, string tokenHash, DateTimeOffset expiresAt, string? deviceInfo, CancellationToken ct = default)
    {
        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAt = expiresAt,
            DeviceInfo = deviceInfo,
        });
        await _db.SaveChangesAsync(ct);
    }

    public async Task<RefreshTokenInfo?> FindRefreshTokenByHashAsync(string tokenHash, CancellationToken ct = default)
    {
        var token = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);
        return token is null ? null : new RefreshTokenInfo(token.Id, token.UserId, token.ExpiresAt, token.RevokedAt);
    }

    public async Task RevokeRefreshTokenAsync(long refreshTokenId, CancellationToken ct = default)
    {
        var token = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Id == refreshTokenId, ct);
        if (token is not null)
        {
            token.RevokedAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task RevokeAllRefreshTokensForUserAsync(Guid userId, CancellationToken ct = default)
    {
        var tokens = await _db.RefreshTokens.Where(t => t.UserId == userId && t.RevokedAt == null).ToListAsync(ct);
        foreach (var token in tokens)
        {
            token.RevokedAt = DateTimeOffset.UtcNow;
        }
        await _db.SaveChangesAsync(ct);
    }
}
