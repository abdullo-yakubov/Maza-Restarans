namespace Maza.Application.Bookings;

public static class BanquetErrorCode
{
    public const string VenueNotFound = "banquet.venue_not_found";
    public const string NotFound = "banquet.not_found";
    public const string InvalidTransition = "banquet.invalid_transition";
}

public class BanquetException : Exception
{
    public string Code { get; }

    public BanquetException(string code, string message) : base(message)
    {
        Code = code;
    }
}
