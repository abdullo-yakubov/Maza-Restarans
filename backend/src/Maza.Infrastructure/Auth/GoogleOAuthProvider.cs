using Google.Apis.Auth;
using Maza.Application.Auth;
using Maza.Infrastructure.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Maza.Infrastructure.Auth;

public class GoogleOAuthProvider : IOAuthProvider
{
    private readonly GoogleOAuthOptions _options;
    private readonly IHostEnvironment _environment;

    public GoogleOAuthProvider(IOptions<GoogleOAuthOptions> options, IHostEnvironment environment)
    {
        _options = options.Value;
        _environment = environment;
    }

    public string ProviderCode => "google";

    public async Task<ExternalUser?> ValidateAsync(string idToken, CancellationToken ct = default)
    {
        if (OAuthMockTokens.IsMockToken(idToken))
        {
            OAuthMockTokens.EnsureAllowed(_environment);
            return OAuthMockTokens.BuildMockUser(idToken, "google.com", "Mock Google User");
        }

        // GoogleJsonWebSignature.ValidateAsync verifies the signature against Google's published
        // JWKS, plus issuer/audience/expiration. Never accept a Google id_token via ReadJwtToken
        // alone — that only parses claims without checking who actually signed them.
        try
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { _options.ClientId },
            });

            return new ExternalUser(
                ProviderUid: payload.Subject,
                Email: payload.Email,
                DisplayName: payload.Name);
        }
        catch (InvalidJwtException ex)
        {
            throw new AuthException(AuthErrorCode.OAuthInvalidToken, $"Google OAuth token is invalid: {ex.Message}");
        }
        catch (Exception ex) when (ex is not AuthException)
        {
            // Fail closed: a transport/cert-fetch failure must never be treated as "token
            // accepted" — surface it as an auth failure (401), not an unrelated 500.
            throw new AuthException(AuthErrorCode.OAuthInvalidToken, $"Google OAuth token could not be verified: {ex.Message}");
        }
    }
}
