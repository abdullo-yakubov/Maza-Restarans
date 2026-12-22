namespace Maza.Application.Voting;

public record CreateVotingRoomRequest(Guid[] VenueIds);
public record VotingRoomCreatedDto(string ShareCode);
public record CastVoteRequest(Guid VenueId, bool Vote);
public record VotingCandidateResultDto(
    Guid VenueId, string VenueName, int VotesFor, int VotesAgainst,
    string? CategoryCode, short? PriceLevel, decimal RatingOverall, string? CoverUrl, bool IsHalal);
public record VotingResultDto(string ShareCode, string Status, VotingCandidateResultDto[] Candidates);

public interface IVotingRepository
{
    Task<VotingRoomCreatedDto> CreateRoomAsync(Guid ownerId, CreateVotingRoomRequest request, CancellationToken ct = default);
    Task<bool> CastVoteAsync(string shareCode, Guid userId, CastVoteRequest request, CancellationToken ct = default);
    Task<VotingResultDto?> GetResultAsync(string shareCode, CancellationToken ct = default);
}
