namespace Maza.Application.Collections;

public record CollectionSummaryDto(long Id, string NameRu, string NameTj, string NameEn, string Type);
public record CollectionVenueDto(Guid Id, string Name, string CategoryCode, decimal RatingOverall, int ReviewsCount, string? CoverUrl);
public record CollectionDetailDto(long Id, string NameRu, string NameTj, string NameEn, string Type, CollectionVenueDto[] Venues);

public interface ICollectionsRepository
{
    Task<IReadOnlyList<CollectionSummaryDto>> GetPublishedAsync(CancellationToken ct = default);
    Task<CollectionDetailDto?> GetByIdAsync(long id, CancellationToken ct = default);
}
