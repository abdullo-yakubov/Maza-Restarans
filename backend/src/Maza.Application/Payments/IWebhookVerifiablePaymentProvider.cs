namespace Maza.Application.Payments;

/// <summary>Outcome of parsing a provider webhook payload.</summary>
public record WebhookParseResult(string ProviderRef, string Status, int? Amount, string? Currency);

/// <summary>
/// Optional capability implemented by real (non-fake) payment providers that receive asynchronous
/// webhook/callback notifications from the gateway (Алиф Моби / Корти Милли). Kept separate from
/// <see cref="IPaymentProvider"/> so the existing fake/sandbox provider and its callers are unaffected.
/// </summary>
public interface IWebhookVerifiablePaymentProvider : IPaymentProvider
{
    /// <summary>
    /// Verifies the HMAC-SHA256 signature of an inbound webhook. <paramref name="rawBody"/> must be the
    /// exact raw request body bytes/string used to compute the signature on the provider's side.
    /// </summary>
    bool VerifySignature(string rawBody, string? signatureHeader);

    /// <summary>Parses the verified webhook payload into a normalized result the controller can act on.</summary>
    WebhookParseResult ParseWebhook(string rawBody);
}
