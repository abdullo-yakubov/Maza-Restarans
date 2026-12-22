using Maza.Domain.Common;
using Maza.Domain.Identity;
using Maza.Domain.Venues;
using NetTopologySuite.Geometries;

namespace Maza.Domain.Reviews;

public class Review : AuditableGuidEntity
{
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string? Purpose { get; set; }
    public string? Text { get; set; }
    public short RatingFood { get; set; }
    public short RatingService { get; set; }
    public short RatingAtmosphere { get; set; }
    public short RatingPrice { get; set; }
    public short RatingCleanliness { get; set; }
    public bool VisitVerified { get; set; }
    public Point? VisitLocation { get; set; }
    public decimal? AntifraudScore { get; set; }
    public string Status { get; set; } = "published";

    public ICollection<ReviewMedia> Media { get; set; } = new List<ReviewMedia>();
    public ICollection<ReviewTag> Tags { get; set; } = new List<ReviewTag>();
    public ICollection<ReviewLike> Likes { get; set; } = new List<ReviewLike>();
    public ICollection<ReviewReply> Replies { get; set; } = new List<ReviewReply>();
    public ICollection<ReviewReport> Reports { get; set; } = new List<ReviewReport>();
}
