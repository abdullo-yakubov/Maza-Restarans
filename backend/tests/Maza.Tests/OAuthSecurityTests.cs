using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Maza.Tests;

// Regression tests for the OAuth signature-verification vulnerability: the old implementation
// used JwtSecurityTokenHandler.ReadJwtToken (parses claims only) instead of ValidateToken /
// GoogleJsonWebSignature.ValidateAsync (verifies signature + issuer + audience + expiration).
// That meant anyone could forge a JWT with an arbitrary "sub"/"email" and log in as any user.
//
// Cases that require a token genuinely signed by Google/Apple's real private key (a valid
// id_token, or one rejected specifically for wrong audience/expiry) cannot be produced
// hermetically in this suite — they're exercised by the underlying, independently-tested
// libraries (Google.Apis.Auth, Microsoft.IdentityModel.Tokens) that production code now calls
// into. What's covered here is that forged/unsigned tokens are rejected, and that the dev-only
// mock shortcut cannot be used outside Development.
[Collection(MazaApiCollection.Name)]
public class OAuthSecurityTests
{
    private readonly MazaApiFactory _factory;

    public OAuthSecurityTests(MazaApiFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("google")]
    [InlineData("apple")]
    public async Task OAuthLogin_WithGarbageToken_Returns401(string provider)
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync($"/api/v1/auth/oauth/{provider}", new { idToken = "not-a-jwt-at-all" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("google")]
    [InlineData("apple")]
    public async Task OAuthLogin_WithForgedUnsignedToken_Returns401(string provider)
    {
        // Well-formed JWT, claims an attacker-chosen sub/email/issuer, but signed with a key
        // that is not Google's/Apple's. Before the fix, ReadJwtToken would have accepted this
        // outright and logged the attacker in as "victim@example.com".
        var forgedToken = BuildForgedToken(
            issuer: provider == "google" ? "https://accounts.google.com" : "https://appleid.apple.com",
            audience: "maza-app",
            subject: "attacker-controlled-sub",
            email: "victim@example.com");

        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync($"/api/v1/auth/oauth/{provider}", new { idToken = forgedToken });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("google", "test-google-token")]
    [InlineData("apple", "test-apple-token")]
    public async Task OAuthLogin_WithMockToken_InDevelopment_Returns200(string provider, string mockToken)
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync($"/api/v1/auth/oauth/{provider}", new { idToken = mockToken });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("google", "test-google-token")]
    [InlineData("apple", "test-apple-token")]
    public async Task OAuthLogin_WithMockToken_OutsideDevelopment_IsRejected(string provider, string mockToken)
    {
        using var productionFactory = _factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.UseSetting("ConnectionStrings:Default", _factory.PostgresConnectionString);
            builder.UseSetting("ConnectionStrings:Redis", _factory.RedisConnectionString);
        });
        var client = productionFactory.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/v1/auth/oauth/{provider}", new { idToken = mockToken });

        Assert.True(
            response.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized,
            $"Expected 401/403, got {(int)response.StatusCode}");
    }

    [Fact]
    public async Task OAuthLogin_WithUnsupportedProvider_Returns501()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/auth/oauth/facebook", new { idToken = "anything" });

        Assert.Equal(HttpStatusCode.NotImplemented, response.StatusCode);
    }

    private static string BuildForgedToken(string issuer, string audience, string subject, string email)
    {
        var signingKey = new SymmetricSecurityKey(Guid.NewGuid().ToByteArray().Concat(Guid.NewGuid().ToByteArray()).ToArray());
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: new[]
            {
                new Claim("sub", subject),
                new Claim("email", email),
            },
            expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
