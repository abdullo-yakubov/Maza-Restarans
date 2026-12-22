using Maza.Domain.Identity;

namespace Maza.Domain.UserActions;

public class Follow
{
    public Guid FollowerId { get; set; }
    public User? Follower { get; set; }
    public Guid FollowingId { get; set; }
    public User? Following { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
