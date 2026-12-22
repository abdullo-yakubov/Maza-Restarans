using Maza.Application.Voting;
using Maza.Domain.Social;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Voting;

public class VotingRepository : IVotingRepository
{
    private readonly MazaDbContext _db;
    private const string CodeChars = "abcdefghijklmnopqrstuvwxyz0123456789";

    public VotingRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<VotingRoomCreatedDto> CreateRoomAsync(Guid ownerId, CreateVotingRoomRequest request, CancellationToken ct = default)
    {
        string shareCode;
        do
        {
            shareCode = GenerateCode();
        }
        while (await _db.VotingRooms.AnyAsync(r => r.ShareCode == shareCode, ct));

        var room = new VotingRoom { OwnerId = ownerId, ShareCode = shareCode, Status = "open" };
        foreach (var venueId in request.VenueIds.Distinct())
        {
            room.Candidates.Add(new VotingCandidate { VenueId = venueId });
        }

        _db.VotingRooms.Add(room);
        await _db.SaveChangesAsync(ct);
        return new VotingRoomCreatedDto(room.ShareCode);
    }

    public async Task<bool> CastVoteAsync(string shareCode, Guid userId, CastVoteRequest request, CancellationToken ct = default)
    {
        var room = await _db.VotingRooms.FirstOrDefaultAsync(r => r.ShareCode == shareCode, ct);
        if (room is null) return false;

        var candidateExists = await _db.VotingCandidates.AnyAsync(c => c.RoomId == room.Id && c.VenueId == request.VenueId, ct);
        if (!candidateExists) return false;

        var vote = await _db.Votes.FirstOrDefaultAsync(v => v.RoomId == room.Id && v.UserId == userId && v.VenueId == request.VenueId, ct);
        if (vote is null)
        {
            _db.Votes.Add(new Vote { RoomId = room.Id, UserId = userId, VenueId = request.VenueId, VoteValue = request.Vote });
        }
        else
        {
            vote.VoteValue = request.Vote;
        }

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<VotingResultDto?> GetResultAsync(string shareCode, CancellationToken ct = default)
    {
        var room = await _db.VotingRooms.AsNoTracking()
            .Include(r => r.Candidates).ThenInclude(c => c.Venue).ThenInclude(v => v!.Category)
            .Include(r => r.Candidates).ThenInclude(c => c.Venue).ThenInclude(v => v!.Media)
            .FirstOrDefaultAsync(r => r.ShareCode == shareCode, ct);
        if (room is null) return null;

        var votes = await _db.Votes.AsNoTracking().Where(v => v.RoomId == room.Id).ToListAsync(ct);

        var candidates = room.Candidates.Select(c => new VotingCandidateResultDto(
            c.VenueId,
            c.Venue?.Name ?? string.Empty,
            votes.Count(v => v.VenueId == c.VenueId && v.VoteValue),
            votes.Count(v => v.VenueId == c.VenueId && !v.VoteValue),
            c.Venue?.Category?.Code,
            c.Venue?.PriceLevel,
            c.Venue?.RatingOverall ?? 0,
            c.Venue?.Media.Where(m => m.IsCover).Select(m => m.Url).FirstOrDefault()
                ?? c.Venue?.Media.OrderBy(m => m.SortOrder).Select(m => m.Url).FirstOrDefault(),
            c.Venue?.IsHalal ?? false))
            .ToArray();

        return new VotingResultDto(room.ShareCode, room.Status, candidates);
    }

    private static string GenerateCode()
    {
        var buffer = new char[6];
        for (var i = 0; i < buffer.Length; i++)
        {
            buffer[i] = CodeChars[Random.Shared.Next(CodeChars.Length)];
        }
        return new string(buffer);
    }
}
