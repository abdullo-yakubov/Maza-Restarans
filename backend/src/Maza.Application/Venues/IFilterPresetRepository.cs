namespace Maza.Application.Venues;

public record FilterPresetDto(long Id, string Name, string FiltersJson, DateTimeOffset CreatedAt);

public interface IFilterPresetRepository
{
    Task<IReadOnlyList<FilterPresetDto>> GetMyPresetsAsync(Guid userId, CancellationToken ct = default);
    Task<FilterPresetDto> CreatePresetAsync(Guid userId, string name, string filtersJson, CancellationToken ct = default);
    Task DeletePresetAsync(Guid userId, long presetId, CancellationToken ct = default);
}
