namespace Maza.Application.Payments;

public record PaymentInitiationResult(string Status, string? RedirectUrl, string? ProviderRef);

/// <summary>
/// Abstraction over a payment gateway. No real provider (Алиф Моби/Корти Милли/ДС/Эсхата) is integrated —
/// no API docs or credentials are available in this environment. See FakePaymentProvider for the
/// local-dev/sandbox implementation; swapping in a real gateway later only requires a new
/// IPaymentProvider implementation + DI registration change.
/// </summary>
public interface IPaymentProvider
{
    string ProviderCode { get; }
    Task<PaymentInitiationResult> InitiateAsync(Guid payerId, int amount, string currency, CancellationToken ct = default);
    Task<bool> RefundAsync(string providerRef, int amount, CancellationToken ct = default);
    Task<string> CheckStatusAsync(string providerRef, CancellationToken ct = default);
}
