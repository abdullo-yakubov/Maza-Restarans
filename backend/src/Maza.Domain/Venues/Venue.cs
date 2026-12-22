using Maza.Domain.Cabinet;
using Maza.Domain.Catalog;
using Maza.Domain.Common;
using Maza.Domain.Geo;
using Maza.Domain.Identity;
using Maza.Domain.Menu;
using Maza.Domain.Reviews;
using NetTopologySuite.Geometries;

namespace Maza.Domain.Venues;

public class Venue : AuditableGuidEntity
{
    public string Name { get; set; } = string.Empty;
    public long CategoryId { get; set; }
    public VenueCategory? Category { get; set; }
    public Guid? OwnerId { get; set; }
    public User? Owner { get; set; }
    public string? Description { get; set; }
    public long CityId { get; set; }
    public City? City { get; set; }
    public long? DistrictId { get; set; }
    public District? District { get; set; }
    public string? Address { get; set; }
    public Point? Location { get; set; }
    public int? AvgCheck { get; set; }
    public short? PriceLevel { get; set; }
    public string? Phone { get; set; }
    public bool IsHalal { get; set; } = true;
    public bool HasAlcohol { get; set; }
    public int? Capacity { get; set; }
    public string? DistanceRoadNote { get; set; }
    public bool IsVerified { get; set; }
    public decimal? PricesMatchMenuScore { get; set; }
    public decimal? PortionsMatchPhotoScore { get; set; }
    public string Status { get; set; } = "draft";
    public decimal RatingOverall { get; set; }
    public int ReviewsCount { get; set; }

    /// <summary>Set when a content-manager "secret guest" visit confirms quality/service in person (distinct from the self-serve <see cref="IsVerified"/> badge).</summary>
    public DateTimeOffset? SecretGuestVerifiedAt { get; set; }
    public string? SecretGuestNotes { get; set; }

    /// <summary>Manually reported by venue staff: free|busy|full. Null when not reported (UI should hide the badge).</summary>
    public string? OccupancyStatus { get; set; }
    public DateTimeOffset? OccupancyUpdatedAt { get; set; }

    public ICollection<VenueCuisine> VenueCuisines { get; set; } = new List<VenueCuisine>();
    public ICollection<VenueFeature> VenueFeatures { get; set; } = new List<VenueFeature>();
    public ICollection<VenueHours> Hours { get; set; } = new List<VenueHours>();
    public ICollection<VenueMedia> Media { get; set; } = new List<VenueMedia>();
    public ICollection<MenuCategory> MenuCategories { get; set; } = new List<MenuCategory>();
    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<VenueStaff> VenueStaffEntries { get; set; } = new List<VenueStaff>();
}
