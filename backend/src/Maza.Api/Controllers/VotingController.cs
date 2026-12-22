using System.Security.Claims;
using Maza.Application.Voting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

public record CreateVotingRoomDto(Guid[] VenueIds);
public record CastVoteDto(Guid VenueId, bool Vote);

[ApiController]
[Route("api/v1/voting-rooms")]
public class VotingController : ControllerBase
{
    private readonly IVotingRepository _repository;

    public VotingController(IVotingRepository repository)
    {
        _repository = repository;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    [Authorize(Policy = "User")]
    public async Task<IActionResult> Create([FromBody] CreateVotingRoomDto dto, CancellationToken ct)
        => Ok(await _repository.CreateRoomAsync(CurrentUserId, new CreateVotingRoomRequest(dto.VenueIds), ct));

    [HttpPost("{code}/vote")]
    [Authorize(Policy = "User")]
    public async Task<IActionResult> Vote(string code, [FromBody] CastVoteDto dto, CancellationToken ct)
    {
        var ok = await _repository.CastVoteAsync(code, CurrentUserId, new CastVoteRequest(dto.VenueId, dto.Vote), ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpGet("{code}/result")]
    [AllowAnonymous]
    public async Task<IActionResult> GetResult(string code, CancellationToken ct)
    {
        var result = await _repository.GetResultAsync(code, ct);
        return result is null ? NotFound() : Ok(result);
    }
}
