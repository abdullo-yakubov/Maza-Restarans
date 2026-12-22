namespace Maza.Application.GiftCertificates;

public record GiftCertificateDto(Guid Id, string RecipientPhone, int Amount, string Code, string Status, DateTimeOffset CreatedAt);
public record CreateGiftCertificateRequest(string RecipientPhone, int Amount);

public interface IGiftCertificateRepository
{
    Task<GiftCertificateDto> CreateAsync(Guid buyerId, CreateGiftCertificateRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<GiftCertificateDto>> GetMyCertificatesAsync(Guid buyerId, CancellationToken ct = default);
}
