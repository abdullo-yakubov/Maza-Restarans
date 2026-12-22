namespace Maza.Infrastructure.Options;

/// <summary>
/// Configuration for the Алиф Моби (Alif Mobi) payment gateway integration.
///
/// ASSUMPTION: No official API documentation/credentials were available while building this
/// integration. The field names and endpoint shape below (BaseUrl + MerchantId + SecretKey,
/// POST {BaseUrl}/v1/payments for init, HMAC-SHA256 signed webhook) are a reasonable best-guess
/// based on common Central-Asian payment-gateway conventions (similar to Click/Payme-style APIs).
/// Before going to production, a human must verify the real endpoint paths, request/response field
/// names, and signature algorithm against Alif Mobi's actual merchant API docs and update only the
/// values here plus the request/response shapes in <see cref="Maza.Infrastructure.Payments.AlifMobiPaymentProvider"/>.
/// </summary>
public class AlifMobiOptions
{
    public const string SectionName = "Payments:AlifMobi";

    /// <summary>When true (default), no real HTTP calls are made — payments are simulated locally.</summary>
    public bool Sandbox { get; set; } = true;

    /// <summary>Base URL of the Alif Mobi merchant API. ASSUMPTION: real production URL must be confirmed.</summary>
    public string BaseUrl { get; set; } = "https://sandbox.alifmobi.tj/api";

    public string MerchantId { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    /// <summary>Shared secret used to verify HMAC-SHA256 signatures on inbound webhooks.</summary>
    public string WebhookSecret { get; set; } = string.Empty;

    /// <summary>Name of the HTTP header carrying the webhook signature. ASSUMPTION: confirm with real docs.</summary>
    public string WebhookSignatureHeader { get; set; } = "X-Alif-Signature";

    /// <summary>In sandbox mode, automatically transition the payment to "succeeded" after this delay (0 = immediately).</summary>
    public int SandboxAutoConfirmDelaySeconds { get; set; } = 0;
}
