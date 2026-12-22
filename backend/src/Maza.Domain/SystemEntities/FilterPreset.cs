using Maza.Domain.Identity;

namespace Maza.Domain.SystemEntities;

/// <summary>Saved catalog/search filter combination — see ТЗ FR-SEARCH-3 "сохранение пресетов фильтров".</summary>
public class FilterPreset
{
    public long Id { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FiltersJson { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
