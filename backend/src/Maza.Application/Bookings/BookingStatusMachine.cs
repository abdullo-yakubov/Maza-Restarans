namespace Maza.Application.Bookings;

public static class BookingStatusMachine
{
    private static readonly Dictionary<string, string[]> Transitions = new()
    {
        ["pending"] = new[] { "confirmed", "cancelled" },
        ["confirmed"] = new[] { "seated", "cancelled", "no_show" },
        ["seated"] = new[] { "completed" },
    };

    public static bool CanTransition(string from, string to) =>
        Transitions.TryGetValue(from, out var allowed) && allowed.Contains(to);
}
