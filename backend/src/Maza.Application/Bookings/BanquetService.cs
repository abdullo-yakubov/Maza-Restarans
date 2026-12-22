namespace Maza.Application.Bookings;

public class BanquetService
{
    private readonly IBanquetRepository _repository;

    public BanquetService(IBanquetRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> CreateRequestAsync(Guid userId, CreateBanquetRequest request, CancellationToken ct = default)
    {
        if (!await _repository.VenueExistsPublishedAsync(request.VenueId, ct))
        {
            throw new BanquetException(BanquetErrorCode.VenueNotFound, "Venue not found or not published.");
        }

        return await _repository.CreateRequestAsync(
            request.VenueId, userId, request.Occasion, request.Guests, request.EventDate, request.Budget, request.Needs, ct);
    }

    public Task<IReadOnlyList<BanquetRequestDto>> GetMyRequestsAsync(Guid userId, CancellationToken ct = default)
        => _repository.GetMyRequestsAsync(userId, ct);
}
