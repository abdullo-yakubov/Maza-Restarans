using Maza.Application.Payments;
using Maza.Domain.Bookings;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Payments;

public class PaymentRepository : IPaymentRepository
{
    private readonly MazaDbContext _db;

    public PaymentRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> CreateAsync(Guid payerId, int amount, string currency, string provider, string? providerRef, string status, CancellationToken ct = default)
    {
        var payment = new Payment
        {
            PayerId = payerId,
            Amount = amount,
            Currency = currency,
            Provider = provider,
            ProviderRef = providerRef,
            Status = status,
        };
        _db.Payments.Add(payment);
        await _db.SaveChangesAsync(ct);
        return payment.Id;
    }

    public Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Payments.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<Payment?> FindByProviderRefAsync(string providerRef, CancellationToken ct = default)
        => _db.Payments.FirstOrDefaultAsync(p => p.ProviderRef == providerRef, ct);

    public async Task UpdateStatusAsync(Guid id, string status, CancellationToken ct = default)
    {
        var payment = await _db.Payments.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (payment is not null)
        {
            payment.Status = status;
            payment.UpdatedAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }
}
