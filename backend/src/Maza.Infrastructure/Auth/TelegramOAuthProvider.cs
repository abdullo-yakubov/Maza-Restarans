using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Maza.Application.Auth;
using Maza.Infrastructure.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Maza.Infrastructure.Auth;

/// <summary>
/// OAuth provider for the Telegram Login Widget (https://core.telegram.org/widgets/login).
///
/// Unlike Google/Apple, Telegram does not issue a signed idToken — the widget posts discrete
/// fields (id, first_name, last_name, username, photo_url, auth_date, hash) directly to our
/// callback. AuthController bridges this into the shared IOAuthProvider.ValidateAsync(string)
/// contract by JSON-serializing a <see cref="TelegramPayload"/> and passing it in place of
/// idToken; this provider deserializes it back and verifies it per Telegram's own algorithm:
///
///   1. Build data-check-string: all received fields except `hash`, sorted alphabetically by key,
///      joined as "key=value" with "\n".
///   2. secret_key = SHA256(bot_token)
///   3. computed_hash = hex(HMAC-SHA256(data_check_string, secret_key))
///   4. Compare computed_hash to the received hash (case-insensitive).
///   5. Reject if auth_date is older than 24 hours.
/// </summary>
public class TelegramOAuthProvider : IOAuthProvider
{
    private static readonly TimeSpan MaxAuthAge = TimeSpan.FromHours(24);

    private readonly TelegramOptions _options;
    private readonly IHostEnvironment _environment;
    private readonly ILogger<TelegramOAuthProvider> _logger;

    public TelegramOAuthProvider(IOptions<TelegramOptions> options, IHostEnvironment environment, ILogger<TelegramOAuthProvider> logger)
    {
        _options = options.Value;
        _environment = environment;
        _logger = logger;
    }

    public string ProviderCode => "telegram";

    public Task<ExternalUser?> ValidateAsync(string idToken, CancellationToken ct = default)
    {
        if (OAuthMockTokens.IsMockToken(idToken))
        {
            OAuthMockTokens.EnsureAllowed(_environment);
            return Task.FromResult<ExternalUser?>(OAuthMockTokens.BuildMockUser(idToken, "telegram.org", "Mock Telegram User"));
        }

        TelegramPayload payload;
        try
        {
            payload = JsonSerializer.Deserialize<TelegramPayload>(idToken)
                ?? throw new AuthException(AuthErrorCode.OAuthInvalidToken, "Telegram payload is empty.");
        }
        catch (JsonException ex)
        {
            throw new AuthException(AuthErrorCode.OAuthInvalidToken, $"Telegram payload could not be parsed: {ex.Message}");
        }

        var authDate = DateTimeOffset.FromUnixTimeSeconds(payload.AuthDate);
        if (DateTimeOffset.UtcNow - authDate > MaxAuthAge)
        {
            throw new AuthException(AuthErrorCode.OAuthInvalidToken, "Telegram login payload has expired (auth_date older than 24h).");
        }

        var isPlaceholderToken = string.IsNullOrWhiteSpace(_options.BotToken);
        if (isPlaceholderToken)
        {
            // Sandbox dev environments often won't have a real bot configured yet. Mirror the
            // graceful-degradation pattern used by HttpSmsSender: never silently "pass" outside
            // Sandbox mode, but in Sandbox mode log instead of hard-failing so the rest of the
            // login flow (user lookup/creation, JWT issuance) can still be exercised locally.
            if (!_options.Sandbox)
            {
                throw new AuthException(AuthErrorCode.OAuthInvalidToken, "Telegram BotToken is not configured.");
            }

            _logger.LogWarning(
                "[TelegramOAuthProvider:Sandbox] Skipping signature verification — BotToken is not configured. " +
                "This MUST NOT happen outside local/dev sandboxes.");
        }
        else if (!VerifySignature(payload, _options.BotToken))
        {
            throw new AuthException(AuthErrorCode.OAuthInvalidToken, "Telegram login payload signature is invalid.");
        }

        var displayName = string.Join(' ', new[] { payload.FirstName, payload.LastName }.Where(s => !string.IsNullOrWhiteSpace(s)));

        return Task.FromResult<ExternalUser?>(new ExternalUser(
            ProviderUid: payload.Id.ToString(),
            Email: null,
            DisplayName: string.IsNullOrWhiteSpace(displayName) ? payload.Username : displayName));
    }

    private static bool VerifySignature(TelegramPayload payload, string botToken)
    {
        // Field order per Telegram docs: all fields actually present, except `hash`, sorted
        // alphabetically by key name.
        var fields = new SortedDictionary<string, string>(StringComparer.Ordinal);
        fields["id"] = payload.Id.ToString();
        if (!string.IsNullOrEmpty(payload.FirstName)) fields["first_name"] = payload.FirstName;
        if (!string.IsNullOrEmpty(payload.LastName)) fields["last_name"] = payload.LastName;
        if (!string.IsNullOrEmpty(payload.Username)) fields["username"] = payload.Username;
        if (!string.IsNullOrEmpty(payload.PhotoUrl)) fields["photo_url"] = payload.PhotoUrl;
        fields["auth_date"] = payload.AuthDate.ToString();

        var dataCheckString = string.Join('\n', fields.Select(kv => $"{kv.Key}={kv.Value}"));

        var secretKey = SHA256.HashData(Encoding.UTF8.GetBytes(botToken));
        var computedHashBytes = HMACSHA256.HashData(secretKey, Encoding.UTF8.GetBytes(dataCheckString));
        var computedHash = Convert.ToHexStringLower(computedHashBytes);

        return string.Equals(computedHash, payload.Hash, StringComparison.OrdinalIgnoreCase);
    }
}
