using Maza.Application.Payments;

namespace Maza.Infrastructure.Payments;

/// <summary>
/// Sandbox payment provider for local development. Deliberate deviation from the ТЗ: no real
/// gateway (Алиф Моби/Корти Милли/ДС/Эсхата) integration exists — no API docs or credentials are
/// available in this environment. Mirrors the IFileStorage/LocalFileStorage precedent for media
/// storage (Фаза 4): behind an abstraction so a real provider can be swapped in later without
/// touching callers. All operations succeed synchronously and immediately.
/// </summary>
public class FakePaymentProvider : IPaymentProvider
{
    public string ProviderCode => "fake";

    public Task<PaymentInitiationResult> InitiateAsync(Guid payerId, int amount, string currency, CancellationToken ct = default)
        => Task.FromResult(new PaymentInitiationResult("succeeded", null, $"FAKE-{Guid.NewGuid():N}"));

    public Task<bool> RefundAsync(string providerRef, int amount, CancellationToken ct = default)
        => Task.FromResult(true);

    public Task<string> CheckStatusAsync(string providerRef, CancellationToken ct = default)
        => Task.FromResult("succeeded");
}
