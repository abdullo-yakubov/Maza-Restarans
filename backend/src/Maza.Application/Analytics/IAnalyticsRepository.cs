namespace Maza.Application.Analytics;

public interface IAnalyticsRepository
{
    Task<FunnelResultDto> GetFunnelAsync(IReadOnlyList<string> steps, DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<AnalyticsOverviewDto> GetOverviewAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
}
