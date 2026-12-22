using System.Net.Http.Json;
using System.Text.Json;
using Maza.Application.Payments;
using Maza.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Maza.Infrastructure.Payments;

/// <summary>
/// Корти Милли (Korti Milli) national card payment gateway adapter. Structurally identical to
/// <see cref="AlifMobiPaymentProvider"/> (same sandbox-first, real-HTTP-when-configured pattern) — kept
/// as a separate class rather than a shared generic implementation because the two gateways' real
/// request/response shapes will very likely diverge once verified against actual docs, and conflating
/// them now would make swapping in the real APIs harder later, not easier.
///
/// Sandbox mode (default): no real HTTP call, synthetic provider ref, immediate or delayed "succeeded".
/// Real mode: POST {BaseUrl}/v1/payments to initiate, GET {BaseUrl}/v1/payments/{providerRef} for status,
/// POST {BaseUrl}/v1/payments/{providerRef}/refund for refunds.
///
/// ASSUMPTION: exact endpoint paths/fields are not confirmed against real Korti Milli merchant docs —
/// see KortiMilliOptions for the disclaimer. Update only the request/response records below and the
/// options/constants once real docs/credentials are available.
/// </summary>
public class KortiMilliPaymentProvider : IWebhookVerifiablePaymentProvider
{
    private readonly HttpClient _httpClient;
    private readonly KortiMilliOptions _options;
    private readonly ILogger<KortiMilliPaymentProvider> _logger;

    public string ProviderCode => "korti_milli";

    public KortiMilliPaymentProvider(IHttpClientFactory httpClientFactory, IOptions<KortiMilliOptions> options, ILogger<KortiMilliPaymentProvider> logger)
    {
        _httpClient = httpClientFactory.CreateClient(nameof(KortiMilliPaymentProvider));
        _options = options.Value;
        _logger = logger;
    }

    private bool IsSandbox => _options.Sandbox || string.IsNullOrWhiteSpace(_options.MerchantId) || string.IsNullOrWhiteSpace(_options.SecretKey);

    public async Task<PaymentInitiationResult> InitiateAsync(Guid payerId, int amount, string currency, CancellationToken ct = default)
    {
        if (IsSandbox)
        {
            var sandboxRef = $"KM-SANDBOX-{Guid.NewGuid():N}";
            _logger.LogInformation("KortiMilli sandbox: simulating payment initiation for payer {PayerId}, amount {Amount} {Currency}, ref {Ref}",
                payerId, amount, currency, sandboxRef);

            var status = _options.SandboxAutoConfirmDelaySeconds <= 0 ? "succeeded" : "pending";
            return new PaymentInitiationResult(status, RedirectUrl: $"https://sandbox.kortimilli.tj/pay/{sandboxRef}", ProviderRef: sandboxRef);
        }

        var request = new KortiInitRequest(_options.MerchantId, amount, currency, payerId.ToString());
        var response = await _httpClient.PostAsJsonAsync($"{_options.BaseUrl}/v1/payments", request, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<KortiInitResponse>(cancellationToken: ct)
            ?? throw new InvalidOperationException("KortiMilli: empty init response.");

        return new PaymentInitiationResult(MapStatus(result.Status), result.PaymentUrl, result.TransactionId);
    }

    public async Task<bool> RefundAsync(string providerRef, int amount, CancellationToken ct = default)
    {
        if (IsSandbox)
        {
            _logger.LogInformation("KortiMilli sandbox: simulating refund of {Amount} for ref {Ref}", amount, providerRef);
            return true;
        }

        var response = await _httpClient.PostAsJsonAsync($"{_options.BaseUrl}/v1/payments/{providerRef}/refund", new { amount }, ct);
        return response.IsSuccessStatusCode;
    }

    public async Task<string> CheckStatusAsync(string providerRef, CancellationToken ct = default)
    {
        if (IsSandbox)
        {
            return "succeeded";
        }

        var response = await _httpClient.GetAsync($"{_options.BaseUrl}/v1/payments/{providerRef}", ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<KortiInitResponse>(cancellationToken: ct);
        return MapStatus(result?.Status ?? "unknown");
    }

    public bool VerifySignature(string rawBody, string? signatureHeader) =>
        HmacSignatureHelper.VerifyHexSignature(_options.WebhookSecret, rawBody, signatureHeader);

    public WebhookParseResult ParseWebhook(string rawBody)
    {
        var payload = JsonSerializer.Deserialize<KortiWebhookPayload>(rawBody, JsonOptions)
            ?? throw new InvalidOperationException("KortiMilli: could not parse webhook payload.");

        return new WebhookParseResult(payload.TransactionId, MapStatus(payload.Status), payload.Amount, payload.Currency);
    }

    private static string MapStatus(string providerStatus) => providerStatus.ToLowerInvariant() switch
    {
        "success" or "succeeded" or "completed" or "paid" => "succeeded",
        "failed" or "declined" or "error" => "failed",
        "refunded" => "refunded",
        _ => "pending",
    };

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private record KortiInitRequest(string MerchantId, int Amount, string Currency, string OrderId);
    private record KortiInitResponse(string TransactionId, string Status, string? PaymentUrl);
    private record KortiWebhookPayload(string TransactionId, string Status, int? Amount, string? Currency);
}
