using Maza.Domain.Identity;

namespace Maza.Domain.Reviews;

public class ReviewLike
{
    public Guid ReviewId { get; set; }
    public Review? Review { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
}
