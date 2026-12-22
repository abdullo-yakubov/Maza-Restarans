using Maza.Domain.Venues;

namespace Maza.Domain.Content;

public class Collection
{
    public long Id { get; set; }
    public string NameRu { get; set; } = string.Empty;
    public string NameTj { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string Type { get; set; } = "editorial"; // editorial | seasonal
    public bool IsPublished { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<CollectionItem> Items { get; set; } = new List<CollectionItem>();
}

public class CollectionItem
{
    public long Id { get; set; }
    public long CollectionId { get; set; }
    public Collection? Collection { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public int SortOrder { get; set; }
}
