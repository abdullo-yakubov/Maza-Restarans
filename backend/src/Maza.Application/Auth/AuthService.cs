namespace Maza.Application.Auth;

public class AuthService
{
    private readonly IOtpStore _otpStore;
    private readonly ISmsSender _smsSender;
    private readonly ITokenService _tokenService;
    private readonly IAuthRepository _repository;
    private readonly IEnumerable<IOAuthProvider> _oauthProviders;

    public AuthService(
        IOtpStore otpStore,
        ISmsSender smsSender,
        ITokenService tokenService,
        IAuthRepository repository,
        IEnumerable<IOAuthProvider> oauthProviders)
    {
        _otpStore = otpStore;
        _smsSender = smsSender;
        _tokenService = tokenService;
        _repository = repository;
        _oauthProviders = oauthProviders;
    }

    public async Task<int> RequestOtpAsync(string phone, CancellationToken ct = default)
    {
        var result = await _otpStore.RequestAsync(phone, ct);
        if (result.Status == OtpRequestStatus.RateLimited)
        {
            throw new AuthException(AuthErrorCode.OtpRateLimited, "Too many OTP requests. Try again later.");
        }

        await _smsSender.SendAsync(phone, $"Maza: ваш код подтверждения — {result.Code}", ct);
        return result.TtlSeconds;
    }

    public async Task<AuthTokensResult> VerifyOtpAsync(string phone, string code, string? deviceInfo, CancellationToken ct = default)
    {
        var verify = await _otpStore.VerifyAsync(phone, code, ct);
        switch (verify.Status)
        {
            case OtpVerifyStatus.Expired:
                throw new AuthException(AuthErrorCode.OtpExpired, "Code expired or not requested.");
            case OtpVerifyStatus.TooManyAttempts:
                throw new AuthException(AuthErrorCode.OtpTooManyAttempts, "Too many verification attempts.");
            case OtpVerifyStatus.InvalidCode:
                throw new AuthException(AuthErrorCode.OtpInvalidCode, "Invalid code.");
        }

        var user = await _repository.FindByPhoneAsync(phone, ct);
        var isNew = user is null;
        user ??= await _repository.CreateUserWithPhoneAsync(phone, ct);

        return await IssueTokensAsync(user, isNew, deviceInfo, ct);
    }

    public async Task<AuthTokensResult> OAuthLoginAsync(string provider, string idToken, string? deviceInfo, CancellationToken ct = default)
    {
        var providerImpl = _oauthProviders.FirstOrDefault(p => p.ProviderCode == provider)
            ?? throw new AuthException(AuthErrorCode.OAuthNotImplemented, $"Provider '{provider}' is not supported.");

        var externalUser = await providerImpl.ValidateAsync(idToken, ct)
            ?? throw new AuthException(AuthErrorCode.OAuthInvalidToken, "Could not validate external token.");

        var user = await _repository.FindByProviderAsync(provider, externalUser.ProviderUid, ct);
        var isNew = user is null;
        user ??= await _repository.CreateUserWithProviderAsync(provider, externalUser.ProviderUid, externalUser.Email, externalUser.DisplayName, ct);

        return await IssueTokensAsync(user, isNew, deviceInfo, ct);
    }

    public async Task<AuthTokensResult> RefreshAsync(string rawRefreshToken, string? deviceInfo, CancellationToken ct = default)
    {
        var hash = _tokenService.HashRefreshToken(rawRefreshToken);
        var existing = await _repository.FindRefreshTokenByHashAsync(hash, ct)
            ?? throw new AuthException(AuthErrorCode.TokenInvalid, "Refresh token not recognized.");

        if (existing.RevokedAt is not null)
        {
            await _repository.RevokeAllRefreshTokensForUserAsync(existing.UserId, ct);
            throw new AuthException(AuthErrorCode.TokenRevoked, "Refresh token was already used. All sessions revoked.");
        }

        if (existing.ExpiresAt < DateTimeOffset.UtcNow)
        {
            throw new AuthException(AuthErrorCode.TokenExpired, "Refresh token expired.");
        }

        await _repository.RevokeRefreshTokenAsync(existing.Id, ct);

        var user = await _repository.FindByIdAsync(existing.UserId, ct)
            ?? throw new AuthException(AuthErrorCode.TokenInvalid, "User for this refresh token no longer exists.");

        return await IssueTokensAsync(user, isNew: false, deviceInfo, ct);
    }

    public async Task LogoutAsync(string rawRefreshToken, CancellationToken ct = default)
    {
        var hash = _tokenService.HashRefreshToken(rawRefreshToken);
        var existing = await _repository.FindRefreshTokenByHashAsync(hash, ct);
        if (existing is not null && existing.RevokedAt is null)
        {
            await _repository.RevokeRefreshTokenAsync(existing.Id, ct);
        }
    }

    private async Task<AuthTokensResult> IssueTokensAsync(Maza.Domain.Identity.User user, bool isNew, string? deviceInfo, CancellationToken ct)
    {
        var roles = await _repository.GetUserRoleCodesAsync(user.Id, ct);
        var access = _tokenService.CreateAccessToken(user, roles);
        var refresh = _tokenService.CreateRefreshToken();
        await _repository.SaveRefreshTokenAsync(user.Id, refresh.TokenHash, refresh.ExpiresAt, deviceInfo, ct);

        return new AuthTokensResult(
            access.Token,
            refresh.Token,
            access.ExpiresInSeconds,
            new AuthUserDto(user.Id, user.Nickname, user.Level, user.Locale, isNew));
    }
}
