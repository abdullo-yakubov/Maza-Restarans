using System.Net.Http.Json;
using System.Text.Json;
using Maza.Application.Payments;
using Maza.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Maza.Infrastructure.Payments;

/// <summary>
/// Алиф Моби (Alif Mobi) payment gateway adapter.
///
/// Sandbox mode (default, <see cref="AlifMobiOptions.Sandbox"/> = true, or no MerchantId/SecretKey
/// configured): no real HTTP call is made. <see cref="InitiateAsync"/> immediately returns a
/// "pending" result with a synthetic provider ref; a real integration would wait for the user to
/// complete the payment in the gateway's UI and then receive a webhook. To simulate that webhook in
/// dev/sandbox use the dev-only POST /api/v1/payments/webhook/alif_mobi endpoint directly, or rely on
/// the configured auto-confirm.
///
/// Real (non-sandbox) mode: makes an HTTP POST to {BaseUrl}/v1/payments to initiate the payment, and
/// GET {BaseUrl}/v1/payments/{providerRef} to check status, and POST {BaseUrl}/v1/payments/{providerRef}/refund
/// to refund. ASSUMPTION: exact endpoint paths/fields are not confirmed against real Alif Mobi docs —
/// see AlifMobiOptions for the disclaimer. Swapping in the real shape later should only require
/// editing the request/response records below and the options/constants, not the calling code.
/// </summary>
public class AlifMobiPaymentProvider : IWebhookVerifiablePaymentProvider
{
    private readonly HttpClient _httpClient;
    private readonly AlifMobiOptions _options;
    private readonly ILogger<AlifMobiPaymentProvider> _logger;

    public string ProviderCode => "alif_mobi";

    public AlifMobiPaymentProvider(IHttpClientFactory httpClientFactory, IOptions<AlifMobiOptions> options, ILogger<AlifMobiPaymentProvider> logger)
    {
        _httpClient = httpClientFactory.CreateClient(nameof(AlifMobiPaymentProvider));
        _options = options.Value;
        _logger = logger;
    }

    private bool IsSandbox => _options.Sandbox || string.IsNullOrWhiteSpace(_options.MerchantId) || string.IsNullOrWhiteSpace(_options.SecretKey);

    public async Task<PaymentInitiationResult> InitiateAsync(Guid payerId, int amount, string currency, CancellationToken ct = default)
    {
        if (IsSandbox)
        {
            var sandboxRef = $"ALIF-SANDBOX-{Guid.NewGuid():N}";
            _logger.LogInformation("AlifMobi sandbox: simulating payment initiation for payer {PayerId}, amount {Amount} {Currency}, ref {Ref}",
                payerId, amount, currency, sandboxRef);

            // ASSUMPTION: a real Alif Mobi payment starts as "pending" until the user completes it in the
            // gateway UI and a webhook confirms it. In sandbox we optionally auto-confirm after a delay
            // (0 = treat as already succeeded, matching FakePaymentProvider's synchronous behavior) so
            // existing flows that expect an immediate "succeeded" keep working without code changes.
            var status = _options.SandboxAutoConfirmDelaySeconds <= 0 ? "succeeded" : "pending";
            return new PaymentInitiationResult(status, RedirectUrl: $"https://sandbox.alifmobi.tj/pay/{sandboxRef}", ProviderRef: sandboxRef);
        }

        // ASSUMPTION: real request/response shape below is a best-effort guess; verify against Alif Mobi docs.
        var request = new AlifInitRequest(_options.MerchantId, amount, currency, payerId.ToString());
        var response = await _httpClient.PostAsJsonAsync($"{_options.BaseUrl}/v1/payments", request, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AlifInitResponse>(cancellationToken: ct)
            ?? throw new InvalidOperationException("AlifMobi: empty init response.");

        return new PaymentInitiationResult(MapStatus(result.Status), result.PaymentUrl, result.TransactionId);
    }

    public async Task<bool> RefundAsync(string providerRef, int amount, CancellationToken ct = default)
    {
        if (IsSandbox)
        {
            _logger.LogInformation("AlifMobi sandbox: simulating refund of {Amount} for ref {Ref}", amount, providerRef);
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
        var result = await response.Content.ReadFromJsonAsync<AlifInitResponse>(cancellationToken: ct);
        return MapStatus(result?.Status ?? "unknown");
    }

    public bool VerifySignature(string rawBody, string? signatureHeader) =>
        HmacSignatureHelper.VerifyHexSignature(_options.WebhookSecret, rawBody, signatureHeader);

    public WebhookParseResult ParseWebhook(string rawBody)
    {
        // ASSUMPTION: webhook payload field names ("transactionId"/"status"/"amount"/"currency") are a
        // best guess pending real Alif Mobi callback documentation.
        var payload = JsonSerializer.Deserialize<AlifWebhookPayload>(rawBody, JsonOptions)
            ?? throw new InvalidOperationException("AlifMobi: could not parse webhook payload.");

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

    private record AlifInitRequest(string MerchantId, int Amount, string Currency, string OrderId);
    private record AlifInitResponse(string TransactionId, string Status, string? PaymentUrl);
    private record AlifWebhookPayload(string TransactionId, string Status, int? Amount, string? Currency);
}
