using Maza.Application.Venues;
using Maza.Domain.SystemEntities;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Venues;

public class FilterPresetRepository : IFilterPresetRepository
{
    private readonly MazaDbContext _db;

    public FilterPresetRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<FilterPresetDto>> GetMyPresetsAsync(Guid userId, CancellationToken ct = default)
        => await _db.FilterPresets.AsNoTracking().Where(p => p.UserId == userId).OrderByDescending(p => p.CreatedAt)
            .Select(p => new FilterPresetDto(p.Id, p.Name, p.FiltersJson, p.CreatedAt))
            .ToListAsync(ct);

    public async Task<FilterPresetDto> CreatePresetAsync(Guid userId, string name, string filtersJson, CancellationToken ct = default)
    {
        var preset = new FilterPreset { UserId = userId, Name = name, FiltersJson = filtersJson };
        _db.FilterPresets.Add(preset);
        await _db.SaveChangesAsync(ct);
        return new FilterPresetDto(preset.Id, preset.Name, preset.FiltersJson, preset.CreatedAt);
    }

    public async Task DeletePresetAsync(Guid userId, long presetId, CancellationToken ct = default)
    {
        var preset = await _db.FilterPresets.FirstOrDefaultAsync(p => p.Id == presetId && p.UserId == userId, ct);
        if (preset is null) return;
        _db.FilterPresets.Remove(preset);
        await _db.SaveChangesAsync(ct);
    }
}
