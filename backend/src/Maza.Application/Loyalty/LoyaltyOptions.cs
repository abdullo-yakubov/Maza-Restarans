namespace Maza.Application.Loyalty;

/// <summary>
/// Configurable constants for the loyalty points loop (earn on review/visit, redeem at booking).
/// Bound from configuration section "Loyalty" (appsettings), with sensible defaults below.
/// </summary>
public class LoyaltyOptions
{
    public const string SectionName = "Loyalty";

    /// <summary>Points awarded when a review is published (status == "published") for the first time.</summary>
    public int PointsPerPublishedReview { get; set; } = 10;

    /// <summary>Points awarded when a visit is geo-verified (Visit.Verified == true).</summary>
    public int PointsPerVerifiedVisit { get; set; } = 5;

    /// <summary>
    /// Conversion rate used when redeeming points against a booking's prepayment amount.
    /// Assumption: 1 loyalty point = 1 somoni (TJS) of prepayment discount. Documented here as the
    /// single source of truth so the rate can be tuned without touching call sites.
    /// </summary>
    public decimal SomoniPerPoint { get; set; } = 1.0m;

    /// <summary>Maximum points a user may redeem in a single booking, regardless of balance (anti-abuse cap).</summary>
    public int MaxPointsRedeemedPerBooking { get; set; } = 500;
}
