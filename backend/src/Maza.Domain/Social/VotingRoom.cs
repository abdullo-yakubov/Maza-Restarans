using Maza.Domain.Identity;
using Maza.Domain.Venues;

namespace Maza.Domain.Social;

public class VotingRoom
{
    public long Id { get; set; }
    public Guid OwnerId { get; set; }
    public User? Owner { get; set; }
    public string ShareCode { get; set; } = string.Empty;
    public string Status { get; set; } = "open"; // open | closed
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<VotingCandidate> Candidates { get; set; } = new();
}

public class VotingCandidate
{
    public long Id { get; set; }
    public long RoomId { get; set; }
    public VotingRoom? Room { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
}

public class Vote
{
    public long RoomId { get; set; }
    public VotingRoom? Room { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public bool VoteValue { get; set; }
}
