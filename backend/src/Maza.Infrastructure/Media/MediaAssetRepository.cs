using Maza.Application.Media;
using Maza.Domain.Media;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Media;

public class MediaAssetRepository : IMediaAssetRepository
{
    private readonly MazaDbContext _db;

    public MediaAssetRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<MediaAsset> CreateAsync(Guid ownerUserId, string type, string url, string? thumbnailUrl, CancellationToken ct = default)
    {
        var asset = new MediaAsset { OwnerUserId = ownerUserId, Type = type, Url = url, ThumbnailUrl = thumbnailUrl };
        _db.MediaAssets.Add(asset);
        await _db.SaveChangesAsync(ct);
        return asset;
    }

    public Task<List<MediaAsset>> GetUnconsumedOwnedAsync(IEnumerable<Guid> ids, Guid ownerUserId, CancellationToken ct = default)
        => _db.MediaAssets.Where(m => ids.Contains(m.Id) && m.OwnerUserId == ownerUserId && !m.Consumed).ToListAsync(ct);

    public async Task MarkConsumedAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        await _db.MediaAssets.Where(m => ids.Contains(m.Id)).ExecuteUpdateAsync(s => s.SetProperty(m => m.Consumed, true), ct);
    }
}
