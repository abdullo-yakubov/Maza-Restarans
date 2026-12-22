using Maza.Application.Follows;
using Maza.Domain.UserActions;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Follows;

public class FollowsRepository : IFollowsRepository
{
    private readonly MazaDbContext _db;

    public FollowsRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<bool> FollowAsync(Guid followerId, Guid followingId, CancellationToken ct = default)
    {
        var userExists = await _db.Users.AnyAsync(u => u.Id == followingId, ct);
        if (!userExists) return false;

        var exists = await _db.Follows.AnyAsync(f => f.FollowerId == followerId && f.FollowingId == followingId, ct);
        if (!exists)
        {
            _db.Follows.Add(new Follow { FollowerId = followerId, FollowingId = followingId });
            await _db.SaveChangesAsync(ct);
        }
        return true;
    }

    public async Task UnfollowAsync(Guid followerId, Guid followingId, CancellationToken ct = default)
    {
        var follow = await _db.Follows.FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowingId == followingId, ct);
        if (follow is not null)
        {
            _db.Follows.Remove(follow);
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task<IReadOnlyList<FollowedUserDto>> GetFollowingAsync(Guid userId, CancellationToken ct = default)
        => await _db.Follows.AsNoTracking().Where(f => f.FollowerId == userId)
            .Select(f => new FollowedUserDto(f.Following!.Id, f.Following.Nickname, f.Following.AvatarUrl, f.Following.IsExpert))
            .ToListAsync(ct);
}
