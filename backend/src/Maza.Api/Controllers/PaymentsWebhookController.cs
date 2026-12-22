using Maza.Application.Bookings;
using Maza.Application.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Maza.Api.Controllers;

/// <summary>
/// Inbound webhook endpoint for asynchronous payment-gateway notifications (Алиф Моби / Корти Милли).
/// Anonymous because gateways call this directly (no user JWT) — security comes from the per-provider
/// HMAC signature check in <see cref="IWebhookVerifiablePaymentProvider.VerifySignature"/> instead.
///
/// Flow: verify signature on the raw body -> parse provider-specific payload -> look up the Payment by
/// provider_ref -> transition its status -> if it just became "succeeded", flip the owning
/// booking/order to the next state. This mirrors what FakePaymentProvider's synchronous "succeeded"
/// result already does today (BookingService/OrderService treat a "succeeded" InitiateAsync result as
/// immediately payable); here the same transition just happens later, out-of-band, when the real
/// gateway confirms asynchronously.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("api/v1/payments/webhook")]
public class PaymentsWebhookController : ControllerBase
{
    private readonly IPaymentProviderResolver _resolver;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly ILogger<PaymentsWebhookController> _logger;

    public PaymentsWebhookController(
        IPaymentProviderResolver resolver,
        IPaymentRepository paymentRepository,
        IBookingRepository bookingRepository,
        ILogger<PaymentsWebhookController> logger)
    {
        _resolver = resolver;
        _paymentRepository = paymentRepository;
        _bookingRepository = bookingRepository;
        _logger = logger;
    }

    [HttpPost("{provider}")]
    public async Task<IActionResult> Receive(string provider, CancellationToken ct)
    {
        string rawBody;
        using (var reader = new StreamReader(Request.Body))
        {
            rawBody = await reader.ReadToEndAsync(ct);
        }

        IPaymentProvider resolved;
        try
        {
            resolved = _resolver.Resolve(provider);
        }
        catch (ArgumentException)
        {
            return NotFound(new { error = $"Unknown payment provider '{provider}'." });
        }

        if (resolved is not IWebhookVerifiablePaymentProvider webhookProvider)
        {
            // The fake/sandbox provider has no webhook channel — nothing to verify or act on.
            return BadRequest(new { error = $"Provider '{provider}' does not support webhooks." });
        }

        var signatureHeader = webhookProvider.ProviderCode switch
        {
            "alif_mobi" => Request.Headers["X-Alif-Signature"].FirstOrDefault(),
            "korti_milli" => Request.Headers["X-KortiMilli-Signature"].FirstOrDefault(),
            _ => Request.Headers["X-Signature"].FirstOrDefault(),
        };

        if (!webhookProvider.VerifySignature(rawBody, signatureHeader))
        {
            _logger.LogWarning("Payment webhook signature verification failed for provider {Provider}", provider);
            return Unauthorized(new { error = "Invalid signature." });
        }

        WebhookParseResult parsed;
        try
        {
            parsed = webhookProvider.ParseWebhook(rawBody);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to parse {Provider} webhook payload", provider);
            return BadRequest(new { error = "Malformed webhook payload." });
        }

        var payment = await _paymentRepository.FindByProviderRefAsync(parsed.ProviderRef, ct);
        if (payment is null)
        {
            _logger.LogWarning("Payment webhook for unknown provider_ref {ProviderRef} ({Provider})", parsed.ProviderRef, provider);
            return NotFound(new { error = "Payment not found for the given provider reference." });
        }

        var previousStatus = payment.Status;
        await _paymentRepository.UpdateStatusAsync(payment.Id, parsed.Status, ct);

        if (previousStatus != "succeeded" && parsed.Status == "succeeded")
        {
            await _bookingRepository.ConfirmBookingByPaymentIdAsync(payment.Id, ct);
        }

        return Ok(new { received = true });
    }
}
