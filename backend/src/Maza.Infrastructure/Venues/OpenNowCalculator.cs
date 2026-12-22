namespace Maza.Infrastructure.Venues;

public static class OpenNowCalculator
{
    // Tajikistan has used a fixed UTC+5 offset with no DST since 1992 (no IANA "Asia/Dushanbe"
    // dependency on the OS tzdata), so a constant offset is simpler and more portable than
    // TimeZoneInfo.FindSystemTimeZoneById, which is not guaranteed to resolve on every OS image.
    private static readonly TimeSpan DushanbeOffset = TimeSpan.FromHours(5);

    public static (short Weekday, TimeOnly Time) NowInDushanbe()
    {
        var now = DateTimeOffset.UtcNow.ToOffset(DushanbeOffset);
        return ((short)now.DayOfWeek, TimeOnly.FromDateTime(now.DateTime));
    }
}
