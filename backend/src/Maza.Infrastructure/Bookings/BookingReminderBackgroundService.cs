using Maza.Application.Auth;
using Maza.Application.Bookings;
using Maza.Application.Notifications;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Maza.Infrastructure.Bookings;

/// <summary>
/// Sends SMS reminders for upcoming bookings, ~2 hours and ~30 minutes before the reservation time
/// (per CLAUDE.md AGENT-4 spec / TZ_Maza_FoodDiscovery.md section 3.6 "напоминание о брони").
/// De-duplication is persisted on the Booking entity itself (Reminder2hSentAt/Reminder30mSentAt),
/// so it survives restarts and Redis eviction.
/// </summary>
public class BookingReminderBackgroundService : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromMinutes(5);

    // Reminder windows: send once the booking start time falls within [target - tolerance, target].
    // Poll runs every 5 minutes, so a 10-minute-wide window guarantees each booking is caught at least once.
    private static readonly TimeSpan TwoHourTarget = TimeSpan.FromHours(2);
    private static readonly TimeSpan ThirtyMinTarget = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan WindowWidth = TimeSpan.FromMinutes(10);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BookingReminderBackgroundService> _logger;

    public BookingReminderBackgroundService(IServiceScopeFactory scopeFactory, ILogger<BookingReminderBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(PollInterval);
        do
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Booking reminder poll failed");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RunOnceAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var bookingRepository = scope.ServiceProvider.GetRequiredService<IBookingRepository>();
        var smsSender = scope.ServiceProvider.GetRequiredService<ISmsSender>();
        var notificationRepository = scope.ServiceProvider.GetRequiredService<INotificationRepository>();

        var now = DateTimeOffset.UtcNow;

        await SendRemindersForWindowAsync(bookingRepository, smsSender, notificationRepository, now, TwoHourTarget, "2h", ct);
        await SendRemindersForWindowAsync(bookingRepository, smsSender, notificationRepository, now, ThirtyMinTarget, "30m", ct);
    }

    private async Task SendRemindersForWindowAsync(
        IBookingRepository bookingRepository,
        ISmsSender smsSender,
        INotificationRepository notificationRepository,
        DateTimeOffset now,
        TimeSpan target,
        string windowLabel,
        CancellationToken ct)
    {
        // Bookings starting within [now + target, now + target + WindowWidth) get this reminder.
        var from = now + target;
        var to = from + WindowWidth;

        var upcoming = await bookingRepository.GetActiveBookingsStartingBetweenAsync(from, to, windowLabel, ct);

        foreach (var booking in upcoming)
        {
            try
            {
                var message = windowLabel == "2h"
                    ? $"Maza: напоминаем — у вас бронь в {booking.VenueName} сегодня в {booking.BookingTime:HH:mm}."
                    : $"Maza: ваша бронь в {booking.VenueName} через 30 минут ({booking.BookingTime:HH:mm}).";

                await smsSender.SendAsync(booking.UserPhone, message, ct);
                await bookingRepository.MarkReminderSentAsync(booking.BookingId, windowLabel, ct);
                await notificationRepository.CreateAsync(booking.UserId, "booking_reminder", message, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send {Window} reminder for booking {BookingId}", windowLabel, booking.BookingId);
            }
        }
    }
}
