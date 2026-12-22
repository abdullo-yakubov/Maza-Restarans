using Maza.Application.GiftCertificates;
using Maza.Domain.Loyalty;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.GiftCertificates;

public class GiftCertificateRepository : IGiftCertificateRepository
{
    private readonly MazaDbContext _db;

    public GiftCertificateRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<GiftCertificateDto> CreateAsync(Guid buyerId, CreateGiftCertificateRequest request, CancellationToken ct = default)
    {
        string code;
        do
        {
            code = "GC-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        }
        while (await _db.GiftCertificates.AnyAsync(g => g.Code == code, ct));

        var certificate = new GiftCertificate
        {
            BuyerId = buyerId,
            RecipientPhone = request.RecipientPhone,
            Amount = request.Amount,
            Code = code,
            Status = "pending",
        };
        _db.GiftCertificates.Add(certificate);
        await _db.SaveChangesAsync(ct);

        return new GiftCertificateDto(certificate.Id, certificate.RecipientPhone, certificate.Amount, certificate.Code, certificate.Status, certificate.CreatedAt);
    }

    public async Task<IReadOnlyList<GiftCertificateDto>> GetMyCertificatesAsync(Guid buyerId, CancellationToken ct = default)
        => await _db.GiftCertificates.AsNoTracking().Where(g => g.BuyerId == buyerId)
            .OrderByDescending(g => g.CreatedAt)
            .Select(g => new GiftCertificateDto(g.Id, g.RecipientPhone, g.Amount, g.Code, g.Status, g.CreatedAt))
            .ToListAsync(ct);
}
