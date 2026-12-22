namespace Maza.Application.Bookings;

public static class OrderErrorCode
{
    public const string VenueNotFound = "order.venue_not_found";
    public const string EmptyOrder = "order.empty";
    public const string InvalidMenuItem = "order.invalid_menu_item";
}

public class OrderException : Exception
{
    public string Code { get; }

    public OrderException(string code, string message) : base(message)
    {
        Code = code;
    }
}
