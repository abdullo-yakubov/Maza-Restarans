namespace Maza.Application.Bookings;

public class BookingOptions
{
    public const string SectionName = "Bookings";

    /// <summary>Fallback max concurrent active bookings per exact date/time slot when the venue has no Capacity set.</summary>
    public int DefaultMaxConcurrentBookings { get; set; } = 20;

    /// <summary>Assumed average party size used to derive a per-slot booking limit from Venue.Capacity (MVP heuristic — there is no true per-timeslot capacity table).</summary>
    public int AssumedPartySize { get; set; } = 4;

    /// <summary>Hours before the booking time within which a cancellation still gets a full refund.</summary>
    public int FullRefundWindowHours { get; set; } = 24;

    /// <summary>Hours before the booking time within which a cancellation gets a partial refund (below FullRefundWindowHours, at/above this value).</summary>
    public int PartialRefundWindowHours { get; set; } = 2;

    public decimal PartialRefundRatio { get; set; } = 0.5m;

    /// <summary>Granularity, in minutes, of bookable time slots derived from venue opening hours.</summary>
    public int SlotIntervalMinutes { get; set; } = 30;
}
