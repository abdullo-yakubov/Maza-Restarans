namespace Maza.Application.Bookings;

public static class BookingErrorCode
{
    public const string VenueNotFound = "booking.venue_not_found";
    public const string NotFound = "booking.not_found";
    public const string SlotUnavailable = "booking.slot_unavailable";
    public const string DateBlocked = "booking.date_blocked";
    public const string InvalidTransition = "booking.invalid_transition";
    public const string InvalidSlot = "booking.invalid_slot";
}

public class BookingException : Exception
{
    public string Code { get; }

    public BookingException(string code, string message) : base(message)
    {
        Code = code;
    }
}
