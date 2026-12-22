using System.IdentityModel.Tokens.Jwt;
using Maza.Application.Auth;
using Maza.Infrastructure.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Maza.Infrastructure.Auth;

public class AppleOAuthProvider : IOAuthProvider
{
    private const string Issuer = "https://appleid.apple.com";
    private const string JwksUrl = "https://appleid.apple.com/auth/keys";
    private static readonly TimeSpan KeysCacheDuration = TimeSpan.FromHours(6);
    private static readonly SemaphoreSlim KeysLock = new(1, 1);
    private static IReadOnlyList<SecurityKey>? _cachedKeys;
    private static DateTimeOffset _cachedAt = DateTimeOffset.MinValue;

    private readonly AppleOAuthOptions _options;
    private readonly IHostEnvironment _environment;
    private readonly HttpClient _httpClient;

    public AppleOAuthProvider(IOptions<AppleOAuthOptions> options, IHostEnvironment environment, HttpClient httpClient)
    {
        _options = options.Value;
        _environment = environment;
        _httpClient = httpClient;
    }

    public string ProviderCode => "apple";

    public async Task<ExternalUser?> ValidateAsync(string idToken, CancellationToken ct = default)
    {
        if (OAuthMockTokens.IsMockToken(idToken))
        {
            OAuthMockTokens.EnsureAllowed(_environment);
            return OAuthMockTokens.BuildMockUser(idToken, "apple.com", "Mock Apple User");
        }

        // Apple does not expose a one-call SDK like Google's GoogleJsonWebSignature, so the
        // signature is verified manually against Apple's published JWKS. ReadJwtToken alone
        // (the previous implementation) never checked the signature, issuer or audience.
        // Key-fetch failures (e.g. Apple's endpoint unreachable) must fail closed (401), not
        // bubble up as an unhandled 500 that could be mistaken for "try again, it'll work".
        try
        {
            var signingKeys = await GetSigningKeysAsync(ct);
            var handler = new JwtSecurityTokenHandler();
            handler.ValidateToken(idToken, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = Issuer,
                ValidateAudience = true,
                ValidAudience = _options.ClientId,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKeys = signingKeys,
                ValidAlgorithms = new[] { SecurityAlgorithms.RsaSha256 },
            }, out var validatedToken);

            var jwt = (JwtSecurityToken)validatedToken;
            var sub = jwt.Subject ?? jwt.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
            var email = jwt.Claims.FirstOrDefault(c => c.Type == "email")?.Value;

            if (string.IsNullOrEmpty(sub))
            {
                throw new AuthException(AuthErrorCode.OAuthInvalidToken, "Apple OAuth token is missing the subject claim.");
            }

            return new ExternalUser(ProviderUid: sub, Email: email, DisplayName: null);
        }
        catch (AuthException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AuthException(AuthErrorCode.OAuthInvalidToken, $"Apple OAuth token is invalid: {ex.Message}");
        }
    }

    private async Task<IReadOnlyList<SecurityKey>> GetSigningKeysAsync(CancellationToken ct)
    {
        if (_cachedKeys is not null && DateTimeOffset.UtcNow - _cachedAt < KeysCacheDuration)
        {
            return _cachedKeys;
        }

        await KeysLock.WaitAsync(ct);
        try
        {
            if (_cachedKeys is not null && DateTimeOffset.UtcNow - _cachedAt < KeysCacheDuration)
            {
                return _cachedKeys;
            }

            var json = await _httpClient.GetStringAsync(JwksUrl, ct);
            var keys = (IReadOnlyList<SecurityKey>)new JsonWebKeySet(json).GetSigningKeys();
            _cachedKeys = keys;
            _cachedAt = DateTimeOffset.UtcNow;
            return keys;
        }
        finally
        {
            KeysLock.Release();
        }
    }
}
