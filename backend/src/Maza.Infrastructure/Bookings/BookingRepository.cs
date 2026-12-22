using Maza.Application.Bookings;
using Maza.Domain.Bookings;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Bookings;

public class BookingRepository : IBookingRepository
{
    private readonly MazaDbContext _db;

    public BookingRepository(MazaDbContext db)
    {
        _db = db;
    }

    public Task<bool> VenueExistsPublishedAsync(Guid venueId, CancellationToken ct = default)
        => _db.Venues.AnyAsync(v => v.Id == venueId && v.Status == "published", ct);

    public Task<int?> GetVenueCapacityAsync(Guid venueId, CancellationToken ct = default)
        => _db.Venues.Where(v => v.Id == venueId).Select(v => v.Capacity).FirstOrDefaultAsync(ct);

    private static readonly string[] ActiveStatuses = { "pending", "confirmed", "seated" };

    public Task<int> CountActiveBookingsAsync(Guid venueId, DateOnly date, TimeOnly time, CancellationToken ct = default)
        => _db.Bookings.CountAsync(
            b => b.VenueId == venueId && b.BookingDate == date && b.BookingTime == time && ActiveStatuses.Contains(b.Status), ct);

    public Task<bool> IsDateBlockedAsync(Guid venueId, DateOnly date, TimeOnly time, CancellationToken ct = default)
        => _db.AvailabilityBlocks.AnyAsync(
            ab => ab.VenueId == venueId && ab.BlockedDate == date
                && (ab.FromTime == null || ab.ToTime == null || (time >= ab.FromTime && time <= ab.ToTime)), ct);

    public async Task<Guid> CreateBookingAsync(
        Guid venueId, Guid userId, DateOnly date, TimeOnly time, int guests, string? note,
        int? prepaymentAmount, Guid? paymentId, string status, CancellationToken ct = default)
    {
        var booking = new Booking
        {
            VenueId = venueId,
            UserId = userId,
            BookingDate = date,
            BookingTime = time,
            GuestsCount = guests,
            Note = note,
            PrepaymentAmount = prepaymentAmount,
            PaymentId = paymentId,
            Status = status,
        };
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync(ct);
        return booking.Id;
    }

    public async Task<OwnedBookingInfo?> GetOwnedBookingAsync(Guid bookingId, Guid userId, CancellationToken ct = default)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId, ct);
        return booking is null
            ? null
            : new OwnedBookingInfo(booking.Id, booking.VenueId, booking.UserId, booking.Status, booking.BookingDate, booking.BookingTime, booking.PrepaymentAmount, booking.PaymentId);
    }

    public async Task<IReadOnlyList<BookingDto>> GetMyBookingsAsync(Guid userId, CancellationToken ct = default)
    {
        return await _db.Bookings
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new BookingDto(
                b.Id, b.VenueId, b.Venue!.Name, b.BookingDate, b.BookingTime, b.GuestsCount, b.Status,
                b.PrepaymentAmount, b.Payment != null ? b.Payment.Status : null, b.Note, b.CreatedAt))
            .ToListAsync(ct);
    }

    public async Task UpdateStatusAsync(Guid bookingId, string status, string? cancellationReason, CancellationToken ct = default)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId, ct);
        if (booking is null) return;

        booking.Status = status;
        booking.UpdatedAt = DateTimeOffset.UtcNow;
        if (status == "cancelled")
        {
            booking.CancelledAt = DateTimeOffset.UtcNow;
            booking.CancellationReason = cancellationReason;
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdatePrepaymentAmountAsync(Guid bookingId, int prepaymentAmount, CancellationToken ct = default)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId, ct);
        if (booking is null) return;

        booking.PrepaymentAmount = prepaymentAmount;
        booking.UpdatedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdatePaymentIdAsync(Guid bookingId, Guid paymentId, CancellationToken ct = default)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId, ct);
        if (booking is null) return;

        booking.PaymentId = paymentId;
        booking.UpdatedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<(TimeOnly OpenTime, TimeOnly CloseTime)>> GetVenueHoursAsync(Guid venueId, short weekday, CancellationToken ct = default)
    {
        var hours = await _db.VenueHours.AsNoTracking()
            .Where(h => h.VenueId == venueId && h.Weekday == weekday && !h.IsRamadan)
            .OrderBy(h => h.OpenTime)
            .Select(h => new { h.OpenTime, h.CloseTime })
            .ToListAsync(ct);

        return hours.Select(h => (h.OpenTime, h.CloseTime)).ToList();
    }

    public async Task<IReadOnlyDictionary<TimeOnly, int>> GetActiveBookingCountsByTimeAsync(Guid venueId, DateOnly date, CancellationToken ct = default)
    {
        var counts = await _db.Bookings
            .Where(b => b.VenueId == venueId && b.BookingDate == date && ActiveStatuses.Contains(b.Status))
            .GroupBy(b => b.BookingTime)
            .Select(g => new { Time = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        return counts.ToDictionary(c => c.Time, c => c.Count);
    }

    public async Task<IReadOnlyList<(TimeOnly? FromTime, TimeOnly? ToTime)>> GetBlockedWindowsAsync(Guid venueId, DateOnly date, CancellationToken ct = default)
    {
        var blocks = await _db.AvailabilityBlocks.AsNoTracking()
            .Where(ab => ab.VenueId == venueId && ab.BlockedDate == date)
            .Select(ab => new { ab.FromTime, ab.ToTime })
            .ToListAsync(ct);

        return blocks.Select(b => (b.FromTime, b.ToTime)).ToList();
    }

    public async Task<IReadOnlyList<UpcomingBookingForReminder>> GetActiveBookingsStartingBetweenAsync(
        DateTimeOffset from, DateTimeOffset to, string reminderWindow, CancellationToken ct = default)
    {
        // BookingDate/BookingTime are stored as separate DateOnly/TimeOnly columns (no combined
        // DateTimeOffset on the entity), so we widen the date range to cover the window and then
        // filter precisely in-memory by composing the local date+time. Bookings are assumed to be
        // in the venue's local time; since the platform currently targets a single timezone
        // (Tajikistan, UTC+5, no DST), we treat BookingDate/BookingTime as UTC+5 wall-clock time.
        var fromDate = DateOnly.FromDateTime(from.UtcDateTime.AddHours(5));
        var toDate = DateOnly.FromDateTime(to.UtcDateTime.AddHours(5));

        var query = _db.Bookings.AsNoTracking()
            .Where(b => ActiveStatuses.Contains(b.Status) && b.BookingDate >= fromDate && b.BookingDate <= toDate);

        query = reminderWindow == "2h"
            ? query.Where(b => b.Reminder2hSentAt == null)
            : query.Where(b => b.Reminder30mSentAt == null);

        var candidates = await query
            .Select(b => new
            {
                b.Id,
                b.UserId,
                UserPhone = b.User!.Phone,
                VenueName = b.Venue!.Name,
                b.BookingDate,
                b.BookingTime,
            })
            .ToListAsync(ct);

        return candidates
            .Where(b =>
            {
                var startUtc = new DateTimeOffset(b.BookingDate.ToDateTime(b.BookingTime), TimeSpan.FromHours(5));
                return startUtc >= from && startUtc < to;
            })
            .Select(b => new UpcomingBookingForReminder(b.Id, b.UserId, b.UserPhone, b.VenueName, b.BookingDate, b.BookingTime))
            .ToList();
    }

    public async Task MarkReminderSentAsync(Guid bookingId, string reminderWindow, CancellationToken ct = default)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId, ct);
        if (booking is null) return;

        if (reminderWindow == "2h") booking.Reminder2hSentAt = DateTimeOffset.UtcNow;
        else booking.Reminder30mSentAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);
    }

    public async Task ConfirmBookingByPaymentIdAsync(Guid paymentId, CancellationToken ct = default)
    {
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.PaymentId == paymentId, ct);
        if (booking is null || !BookingStatusMachine.CanTransition(booking.Status, "confirmed"))
        {
            return;
        }

        booking.Status = "confirmed";
        booking.UpdatedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(ct);
    }
}
