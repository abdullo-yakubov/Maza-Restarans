namespace Maza.Application.Analytics;

public record FunnelStepDto(string EventType, int SessionCount, double ConversionFromPrevious, double ConversionFromFirst);
public record FunnelResultDto(DateOnly From, DateOnly To, IReadOnlyList<FunnelStepDto> Steps);

public record EventCountDto(string EventType, int Count);
public record DailyEventCountDto(DateOnly Date, string EventType, int Count);

public record AnalyticsOverviewDto(
    DateOnly From, DateOnly To,
    IReadOnlyList<EventCountDto> TotalsByType,
    IReadOnlyList<DailyEventCountDto> DailySeries,
    IReadOnlyList<TopVenueEventDto> TopVenuesByViews,
    IReadOnlyList<TopVenueEventDto> TopVenuesByBookings);

public record TopVenueEventDto(Guid VenueId, string VenueName, int Count);
