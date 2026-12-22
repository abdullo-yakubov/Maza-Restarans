using Maza.Domain.Media;

namespace Maza.Application.Media;

public interface IMediaAssetRepository
{
    Task<MediaAsset> CreateAsync(Guid ownerUserId, string type, string url, string? thumbnailUrl, CancellationToken ct = default);
    Task<List<MediaAsset>> GetUnconsumedOwnedAsync(IEnumerable<Guid> ids, Guid ownerUserId, CancellationToken ct = default);
    Task MarkConsumedAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
}
