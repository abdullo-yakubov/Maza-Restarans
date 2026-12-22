namespace Maza.Application.Reviews;

public class ReviewOptions
{
    public const string SectionName = "Reviews";

    public int GeoVerificationRadiusMeters { get; set; } = 300;
    public decimal AntifraudPendingThreshold { get; set; } = 0.6m;
    public int EditWindowDays { get; set; } = 7;
    public int RecentVisitWindowDays { get; set; } = 30;
}
