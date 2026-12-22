using Maza.Domain.Catalog;
using Maza.Domain.Common;
using Maza.Domain.Venues;

namespace Maza.Domain.Menu;

public class MenuItem : GuidEntity
{
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public long MenuCategoryId { get; set; }
    public MenuCategory? MenuCategory { get; set; }
    public long? DishId { get; set; }
    public Dish? Dish { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Price { get; set; }
    public string? PhotoUrl { get; set; }
    public bool IsAvailable { get; set; } = true;
    public bool IsHalal { get; set; } = true;
}
