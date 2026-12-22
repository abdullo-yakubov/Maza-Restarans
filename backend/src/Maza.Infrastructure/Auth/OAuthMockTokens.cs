using Maza.Application.Auth;
using Microsoft.Extensions.Hosting;

namespace Maza.Infrastructure.Auth;

/// <summary>
/// Dev-only shortcut so integration tests and local development don't need real Google/Apple
/// tokens. Must never be reachable outside Development — gated by <see cref="EnsureAllowed"/>.
/// </summary>
internal static class OAuthMockTokens
{
    private static readonly string[] Prefixes = { "mock_", "test_", "mock:", "test:", "fake:" };
    private static readonly string[] LegacyExactTokens = { "test-google-token", "test-apple-token" };

    public static bool IsMockToken(string idToken) =>
        Prefixes.Any(p => idToken.StartsWith(p, StringComparison.Ordinal))
        || LegacyExactTokens.Contains(idToken);

    public static void EnsureAllowed(IHostEnvironment environment)
    {
        if (!environment.IsDevelopment())
        {
            throw new AuthException(AuthErrorCode.OAuthMockDisabled, "Mock OAuth tokens are disabled outside Development.");
        }
    }

    public static ExternalUser BuildMockUser(string idToken, string mockDomain, string mockDisplayName) =>
        new(ProviderUid: idToken, Email: $"mock.user@{mockDomain}", DisplayName: mockDisplayName);
}
