namespace Maza.Application.Follows;

public record FollowedUserDto(Guid Id, string Nickname, string? AvatarUrl, bool IsExpert);

public interface IFollowsRepository
{
    Task<bool> FollowAsync(Guid followerId, Guid followingId, CancellationToken ct = default);
    Task UnfollowAsync(Guid followerId, Guid followingId, CancellationToken ct = default);
    Task<IReadOnlyList<FollowedUserDto>> GetFollowingAsync(Guid userId, CancellationToken ct = default);
}
