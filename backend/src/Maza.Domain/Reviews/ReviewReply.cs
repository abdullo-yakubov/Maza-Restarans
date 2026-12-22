using Maza.Domain.Identity;
using Maza.Domain.Venues;

namespace Maza.Domain.Reviews;

public class ReviewReply
{
    public long Id { get; set; }
    public Guid ReviewId { get; set; }
    public Review? Review { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public Guid AuthorId { get; set; }
    public User? Author { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
