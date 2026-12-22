using System.Text;
using Maza.Application.Common;

namespace Maza.Application.Venues;

public class VenuesQueryService
{
    private readonly IVenueQueryRepository _repository;
    private readonly ICacheService _cache;

    public VenuesQueryService(IVenueQueryRepository repository, ICacheService cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public Task<PagedResult<VenueListItemDto>> GetVenuesAsync(VenueListFilter filter, CancellationToken ct = default)
    {
        // Geo queries use real-world coordinates with effectively unbounded cardinality,
        // so they are never cached (a coarse grid key was considered but skipped for MVP simplicity).
        if (filter.Lat is not null || filter.Lng is not null)
        {
            return _repository.GetVenuesAsync(filter, ct);
        }

        var key = $"venues:list:{BuildFilterKey(filter)}";
        return _cache.GetOrCreateAsync(key, TimeSpan.FromSeconds(90), () => _repository.GetVenuesAsync(filter, ct), ct)!;
    }

    public Task<VenueDetailDto?> GetVenueDetailAsync(Guid id, CancellationToken ct = default)
    {
        var key = $"venues:detail:{id}";
        return _cache.GetOrCreateAsync(key, TimeSpan.FromSeconds(300), () => _repository.GetVenueDetailAsync(id, ct), ct);
    }

    public Task<MenuCategoryDto[]?> GetVenueMenuAsync(Guid id, CancellationToken ct = default)
        => _repository.GetVenueMenuAsync(id, ct);

    public Task<PagedResult<ReviewListItemDto>?> GetVenueReviewsAsync(Guid id, ReviewSort sort, int page, int pageSize, Guid? currentUserId = null, CancellationToken ct = default)
        => _repository.GetVenueReviewsAsync(id, sort, page, pageSize, currentUserId, ct);

    public Task<(MapPointDto[] Points, int Total)> GetMapPointsAsync(VenueMapFilter filter, CancellationToken ct = default)
        => _repository.GetMapPointsAsync(filter, ct);

    public Task<int?> GetCurrentAvgCheckAsync(Guid id, CancellationToken ct = default)
        => _repository.GetCurrentAvgCheckAsync(id, ct);

    public Task<PriceHistoryPointDto[]?> GetPriceHistoryAsync(Guid id, CancellationToken ct = default)
        => _repository.GetPriceHistoryAsync(id, ct);

    private static string BuildFilterKey(VenueListFilter f)
    {
        var sb = new StringBuilder();
        sb.Append(f.Q).Append('|')
          .Append(f.Category).Append('|')
          .Append(string.Join(',', f.Cuisines.OrderBy(c => c))).Append('|')
          .Append(f.PriceLevel).Append('|').Append(f.MinPrice).Append('|').Append(f.MaxPrice).Append('|')
          .Append(f.RatingMin).Append('|')
          .Append(f.DistrictId).Append('|')
          .Append(f.Purpose).Append('|')
          .Append(string.Join(',', f.Features.OrderBy(x => x))).Append('|')
          .Append(f.Dish).Append('|')
          .Append(f.Halal).Append('|').Append(f.HasAlcohol).Append('|').Append(f.OpenNow).Append('|')
          .Append(f.IsRamadanMenu).Append('|')
          .Append(f.Sort).Append('|').Append(f.Page).Append('|').Append(f.PageSize);
        return sb.ToString();
    }
}
