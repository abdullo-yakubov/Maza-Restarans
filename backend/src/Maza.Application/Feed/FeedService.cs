namespace Maza.Application.Feed;

public class FeedService
{
    private readonly IFeedRepository _repository;

    public FeedService(IFeedRepository repository)
    {
        _repository = repository;
    }

    public Task<FeedPageResult> GetVideoFeedAsync(string? cursor, int pageSize, CancellationToken ct = default)
        => _repository.GetVideoFeedAsync(cursor, pageSize, ct);
}
