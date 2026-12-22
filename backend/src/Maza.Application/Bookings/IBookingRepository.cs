namespace Maza.Application.Bookings;

public interface IBookingRepository
{
    Task<bool> VenueExistsPublishedAsync(Guid venueId, CancellationToken ct = default);
    Task<int?> GetVenueCapacityAsync(Guid venueId, CancellationToken ct = default);
    Task<int> CountActiveBookingsAsync(Guid venueId, DateOnly date, TimeOnly time, CancellationToken ct = default);
    Task<bool> IsDateBlockedAsync(Guid venueId, DateOnly date, TimeOnly time, CancellationToken ct = default);
    Task<Guid> CreateBookingAsync(Guid venueId, Guid userId, DateOnly date, TimeOnly time, int guests, string? note, int? prepaymentAmount, Guid? paymentId, string status, CancellationToken ct = default);
    Task<OwnedBookingInfo?> GetOwnedBookingAsync(Guid bookingId, Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<BookingDto>> GetMyBookingsAsync(Guid userId, CancellationToken ct = default);
    Task UpdateStatusAsync(Guid bookingId, string status, string? cancellationReason, CancellationToken ct = default);

    /// <summary>Adjusts the prepayment amount after points redemption is applied (e.g. discounting the booking's prepayment).</summary>
    Task UpdatePrepaymentAmountAsync(Guid bookingId, int prepaymentAmount, CancellationToken ct = default);

    /// <summary>Attaches a payment id to an already-created booking once payment initiation succeeds.</summary>
    Task UpdatePaymentIdAsync(Guid bookingId, Guid paymentId, CancellationToken ct = default);

    /// <summary>Opening-hours windows for the venue on the given weekday (non-Ramadan), ordered by open time.</summary>
    Task<IReadOnlyList<(TimeOnly OpenTime, TimeOnly CloseTime)>> GetVenueHoursAsync(Guid venueId, short weekday, CancellationToken ct = default);

    /// <summary>Active-booking counts grouped by exact slot time for the given venue/date.</summary>
    Task<IReadOnlyDictionary<TimeOnly, int>> GetActiveBookingCountsByTimeAsync(Guid venueId, DateOnly date, CancellationToken ct = default);

    /// <summary>Manager-defined blackout windows for the given venue/date. A null From/To means the whole day is blocked.</summary>
    Task<IReadOnlyList<(TimeOnly? FromTime, TimeOnly? ToTime)>> GetBlockedWindowsAsync(Guid venueId, DateOnly date, CancellationToken ct = default);

    /// <summary>
    /// Active (pending/confirmed/seated) bookings whose date+time falls within [from, to) and which
    /// have not yet had the given reminder window ("2h" or "30m") sent — used by the reminder
    /// background service to find bookings starting "soon". Returns the user's phone for SMS dispatch.
    /// </summary>
    Task<IReadOnlyList<UpcomingBookingForReminder>> GetActiveBookingsStartingBetweenAsync(
        DateTimeOffset from, DateTimeOffset to, string reminderWindow, CancellationToken ct = default);

    /// <summary>Persists that the given reminder window ("2h" or "30m") has been sent for this booking, so it isn't sent again.</summary>
    Task MarkReminderSentAsync(Guid bookingId, string reminderWindow, CancellationToken ct = default);

    /// <summary>
    /// Transitions the booking that references the given (now-succeeded) PaymentId from "pending" to
    /// "confirmed". Used by the payment webhook flow once a real gateway (Alif Mobi / Korti Milli)
    /// asynchronously confirms a prepayment. No-op if no booking references this payment, or if the
    /// booking isn't in a state that can transition to "confirmed" (see BookingStatusMachine).
    /// </summary>
    Task ConfirmBookingByPaymentIdAsync(Guid paymentId, CancellationToken ct = default);
}

/// <summary>Projection of a booking used to send reminder SMS — see <see cref="IBookingRepository.GetActiveBookingsStartingBetweenAsync"/>.</summary>
public record UpcomingBookingForReminder(
    Guid BookingId,
    Guid UserId,
    string UserPhone,
    string VenueName,
    DateOnly BookingDate,
    TimeOnly BookingTime);
