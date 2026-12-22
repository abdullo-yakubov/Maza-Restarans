namespace Maza.Infrastructure.Options;

/// <summary>
/// Configuration for the Корти Милли (Korti Milli) national card payment gateway integration.
///
/// ASSUMPTION: No official API documentation/credentials were available while building this
/// integration. The field names and endpoint shape below mirror the same generic
/// init-payment + signed-webhook pattern used for Alif Mobi. Before going to production, a human
/// must verify the real endpoint paths, request/response field names, and signature algorithm
/// against Korti Milli's actual merchant API docs and update only the values here plus the
/// request/response shapes in <see cref="Maza.Infrastructure.Payments.KortiMilliPaymentProvider"/>.
/// </summary>
public class KortiMilliOptions
{
    public const string SectionName = "Payments:KortiMilli";

    /// <summary>When true (default), no real HTTP calls are made — payments are simulated locally.</summary>
    public bool Sandbox { get; set; } = true;

    /// <summary>Base URL of the Korti Milli merchant API. ASSUMPTION: real production URL must be confirmed.</summary>
    public string BaseUrl { get; set; } = "https://sandbox.kortimilli.tj/api";

    public string MerchantId { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    /// <summary>Shared secret used to verify HMAC-SHA256 signatures on inbound webhooks.</summary>
    public string WebhookSecret { get; set; } = string.Empty;

    /// <summary>Name of the HTTP header carrying the webhook signature. ASSUMPTION: confirm with real docs.</summary>
    public string WebhookSignatureHeader { get; set; } = "X-KortiMilli-Signature";

    /// <summary>In sandbox mode, automatically transition the payment to "succeeded" after this delay (0 = immediately).</summary>
    public int SandboxAutoConfirmDelaySeconds { get; set; } = 0;
}
