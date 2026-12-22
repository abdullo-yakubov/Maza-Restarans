using Maza.Application.Common;

namespace Maza.Application.Analytics;

public class AnalyticsService
{
    private static readonly string[] DefaultFunnelSteps =
    {
        AnalyticsEventTypes.Search, AnalyticsEventTypes.View, AnalyticsEventTypes.Booking, AnalyticsEventTypes.Review,
    };

    private readonly IAnalyticsRepository _repository;

    public AnalyticsService(IAnalyticsRepository repository)
    {
        _repository = repository;
    }

    public Task<FunnelResultDto> GetFunnelAsync(string[]? steps, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var resolvedSteps = (steps is { Length: > 0 } ? steps : DefaultFunnelSteps)
            .Where(s => AnalyticsEventTypes.All.Contains(s))
            .Distinct()
            .ToArray();

        if (resolvedSteps.Length == 0)
        {
            resolvedSteps = DefaultFunnelSteps;
        }

        return _repository.GetFunnelAsync(resolvedSteps, from, to, ct);
    }

    public Task<AnalyticsOverviewDto> GetOverviewAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
        => _repository.GetOverviewAsync(from, to, ct);
}
