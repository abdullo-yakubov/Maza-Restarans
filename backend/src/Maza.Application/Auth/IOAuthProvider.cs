using System.Text.Json.Serialization;

namespace Maza.Application.Auth;

public record ExternalUser(string ProviderUid, string? Email, string? DisplayName);

public interface IOAuthProvider
{
    string ProviderCode { get; }
    Task<ExternalUser?> ValidateAsync(string idToken, CancellationToken ct = default);
}

/// <summary>
/// Raw payload posted by the Telegram Login Widget (https://core.telegram.org/widgets/login).
/// Lives in Application (not Api.Contracts) so that Maza.Infrastructure's TelegramOAuthProvider
/// can deserialize it without an Infrastructure -> Api dependency. AuthController accepts the
/// same shape as part of OAuthLoginDto and forwards it JSON-serialized through the existing
/// IOAuthProvider.ValidateAsync(string idToken) contract.
/// </summary>
public record TelegramPayload(
    long Id,
    [property: JsonPropertyName("first_name")] string? FirstName,
    [property: JsonPropertyName("last_name")] string? LastName,
    string? Username,
    [property: JsonPropertyName("photo_url")] string? PhotoUrl,
    [property: JsonPropertyName("auth_date")] long AuthDate,
    string Hash);
