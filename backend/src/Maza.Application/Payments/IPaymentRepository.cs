using Maza.Domain.Bookings;

namespace Maza.Application.Payments;

public interface IPaymentRepository
{
    Task<Guid> CreateAsync(Guid payerId, int amount, string currency, string provider, string? providerRef, string status, CancellationToken ct = default);
    Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task UpdateStatusAsync(Guid id, string status, CancellationToken ct = default);

    /// <summary>Looks up a payment by the gateway-issued reference (provider_ref) — used by the inbound webhook handler.</summary>
    Task<Payment?> FindByProviderRefAsync(string providerRef, CancellationToken ct = default);
}
