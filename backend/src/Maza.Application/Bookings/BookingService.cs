using Maza.Application.Loyalty;
using Maza.Application.Payments;
using Microsoft.Extensions.Options;

namespace Maza.Application.Bookings;

public class BookingService
{
    private readonly IBookingRepository _repository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IPaymentProviderResolver _paymentProviderResolver;
    private readonly LoyaltyService _loyaltyService;
    private readonly BookingOptions _options;
    private readonly LoyaltyOptions _loyaltyOptions;

    public BookingService(
        IBookingRepository repository,
        IPaymentRepository paymentRepository,
        IPaymentProviderResolver paymentProviderResolver,
        LoyaltyService loyaltyService,
        IOptions<BookingOptions> options,
        IOptions<LoyaltyOptions> loyaltyOptions)
    {
        _repository = repository;
        _paymentRepository = paymentRepository;
        _paymentProviderResolver = paymentProviderResolver;
        _loyaltyService = loyaltyService;
        _options = options.Value;
        _loyaltyOptions = loyaltyOptions.Value;
    }

    public async Task<BookingCreatedDto> CreateBookingAsync(Guid userId, CreateBookingRequest request, CancellationToken ct = default)
    {
        if (!await _repository.VenueExistsPublishedAsync(request.VenueId, ct))
        {
            throw new BookingException(BookingErrorCode.VenueNotFound, "Venue not found or not published.");
        }

        var hours = await _repository.GetVenueHoursAsync(request.VenueId, (short)request.Date.DayOfWeek, ct);
        if (hours.Count > 0 && !IsWithinSlotGrid(hours, request.Time))
        {
            throw new BookingException(BookingErrorCode.InvalidSlot, "The requested time is outside opening hours or not a valid booking slot.");
        }

        if (await _repository.IsDateBlockedAsync(request.VenueId, request.Date, request.Time, ct))
        {
            throw new BookingException(BookingErrorCode.DateBlocked, "The venue is not accepting bookings for this date/time.");
        }

        var capacity = await _repository.GetVenueCapacityAsync(request.VenueId, ct);
        var maxConcurrent = ResolveMaxConcurrent(capacity);

        var activeCount = await _repository.CountActiveBookingsAsync(request.VenueId, request.Date, request.Time, ct);
        if (activeCount >= maxConcurrent)
        {
            throw new BookingException(BookingErrorCode.SlotUnavailable, "This time slot is fully booked. Please choose another time.");
        }

        int? prepaymentAmount = request.RequestPrepayment && request.PrepaymentAmount is > 0 ? request.PrepaymentAmount : null;

        if (request.PointsToRedeem is > 0 && prepaymentAmount is null)
        {
            throw new BookingException(BookingErrorCode.InvalidSlot, "Points can only be redeemed against a booking that requests prepayment.");
        }

        var pointsToRedeem = request.PointsToRedeem is > 0 ? request.PointsToRedeem.Value : 0;

        // Points are redeemed against the booking's prepayment amount (1 point = LoyaltyOptions.SomoniPerPoint
        // somoni discount, see LoyaltyOptions). The ledger entry (point_transactions.ref_id) must reference a
        // real booking id, so we create the booking row first at its full (pre-discount) prepayment amount,
        // then atomically redeem the points keyed by that bookingId. LoyaltyService.RedeemForBookingAsync does
        // the balance-check-and-deduct as a single DB transaction (see LoyaltyRepository.TryRedeemAsync), so a
        // concurrent redeem on the same account cannot double-spend. If redemption fails (insufficient balance,
        // over the per-booking cap, or a race lost to a concurrent redeem) we leave the booking at its full
        // prepayment amount and report 0 points redeemed — the booking itself is never left in a partially
        // adjusted/inconsistent state.
        var bookingId = await _repository.CreateBookingAsync(
            request.VenueId, userId, request.Date, request.Time, request.Guests, request.Note, prepaymentAmount, null, "pending", ct);

        var finalPrepaymentAmount = prepaymentAmount;
        var pointsRedeemed = 0;
        if (pointsToRedeem > 0)
        {
            try
            {
                var discount = await _loyaltyService.RedeemForBookingAsync(userId, pointsToRedeem, bookingId, ct);
                pointsRedeemed = pointsToRedeem;
                finalPrepaymentAmount = Math.Max(0, prepaymentAmount!.Value - discount);
                await _repository.UpdatePrepaymentAmountAsync(bookingId, finalPrepaymentAmount.Value, ct);
            }
            catch (LoyaltyException)
            {
                // Insufficient balance or over the cap — keep the booking at its full prepayment amount.
            }
        }

        Guid? paymentId = null;
        if (finalPrepaymentAmount is > 0)
        {
            var paymentProvider = _paymentProviderResolver.Resolve(request.PaymentProvider);
            var initiation = await paymentProvider.InitiateAsync(userId, finalPrepaymentAmount.Value, "TJS", ct);
            paymentId = await _paymentRepository.CreateAsync(userId, finalPrepaymentAmount.Value, "TJS", paymentProvider.ProviderCode, initiation.ProviderRef, initiation.Status, ct);
            await _repository.UpdatePaymentIdAsync(bookingId, paymentId.Value, ct);
        }

        return new BookingCreatedDto(bookingId, "pending", finalPrepaymentAmount, DateTimeOffset.UtcNow, pointsRedeemed);
    }

    public async Task<IReadOnlyList<BookingDto>> GetMyBookingsAsync(Guid userId, CancellationToken ct = default)
        => await _repository.GetMyBookingsAsync(userId, ct);

    public async Task CancelBookingAsync(Guid bookingId, Guid userId, CancellationToken ct = default)
    {
        var booking = await _repository.GetOwnedBookingAsync(bookingId, userId, ct)
            ?? throw new BookingException(BookingErrorCode.NotFound, "Booking not found.");

        if (!BookingStatusMachine.CanTransition(booking.Status, "cancelled"))
        {
            throw new BookingException(BookingErrorCode.InvalidTransition, $"Cannot cancel a booking with status '{booking.Status}'.");
        }

        if (booking.PrepaymentAmount is > 0 && booking.PaymentId is Guid paymentId)
        {
            var bookingDateTime = booking.BookingDate.ToDateTime(booking.BookingTime, DateTimeKind.Utc);
            var hoursUntil = (bookingDateTime - DateTime.UtcNow).TotalHours;

            var payment = await _paymentRepository.GetByIdAsync(paymentId, ct);
            if (payment is not null && payment.Status == "succeeded")
            {
                var refundRatio = hoursUntil >= _options.FullRefundWindowHours ? 1.0m
                    : hoursUntil >= _options.PartialRefundWindowHours ? _options.PartialRefundRatio
                    : 0m;

                if (refundRatio > 0)
                {
                    var refundAmount = (int)Math.Round(booking.PrepaymentAmount.Value * refundRatio);
                    var paymentProvider = _paymentProviderResolver.Resolve(payment.Provider);
                    await paymentProvider.RefundAsync(payment.ProviderRef ?? string.Empty, refundAmount, ct);
                    await _paymentRepository.UpdateStatusAsync(paymentId, "refunded", ct);
                }
            }
        }

        await _repository.UpdateStatusAsync(bookingId, "cancelled", "Cancelled by user", ct);
    }

    public async Task<AvailabilityDto> GetAvailabilityAsync(Guid venueId, DateOnly date, CancellationToken ct = default)
    {
        if (!await _repository.VenueExistsPublishedAsync(venueId, ct))
        {
            throw new BookingException(BookingErrorCode.VenueNotFound, "Venue not found or not published.");
        }

        var hours = await _repository.GetVenueHoursAsync(venueId, (short)date.DayOfWeek, ct);
        if (hours.Count == 0)
        {
            return new AvailabilityDto(venueId, date, Array.Empty<AvailabilitySlotDto>());
        }

        var capacity = await _repository.GetVenueCapacityAsync(venueId, ct);
        var maxConcurrent = ResolveMaxConcurrent(capacity);

        var activeCounts = await _repository.GetActiveBookingCountsByTimeAsync(venueId, date, ct);
        var blockedWindows = await _repository.GetBlockedWindowsAsync(venueId, date, ct);

        var slots = new List<AvailabilitySlotDto>();
        foreach (var slotTime in EnumerateSlots(hours))
        {
            var blocked = blockedWindows.Any(w =>
                w.FromTime is null || w.ToTime is null || (slotTime >= w.FromTime && slotTime <= w.ToTime));

            var activeCount = activeCounts.TryGetValue(slotTime, out var count) ? count : 0;
            var remaining = Math.Max(0, maxConcurrent - activeCount);

            slots.Add(new AvailabilitySlotDto(slotTime, !blocked && remaining > 0, blocked ? 0 : remaining));
        }

        return new AvailabilityDto(venueId, date, slots);
    }

    private int ResolveMaxConcurrent(int? capacity) =>
        capacity.HasValue ? Math.Max(1, capacity.Value / _options.AssumedPartySize) : _options.DefaultMaxConcurrentBookings;

    private bool IsWithinSlotGrid(IReadOnlyList<(TimeOnly OpenTime, TimeOnly CloseTime)> hours, TimeOnly time) =>
        hours.Any(h => EnumerateSlots(new[] { h }).Contains(time));

    private IEnumerable<TimeOnly> EnumerateSlots(IReadOnlyList<(TimeOnly OpenTime, TimeOnly CloseTime)> hours)
    {
        var interval = TimeSpan.FromMinutes(_options.SlotIntervalMinutes);
        foreach (var (open, close) in hours)
        {
            for (var t = open; t <= close; t = t.Add(interval))
            {
                yield return t;
                if (t.Add(interval) < t) yield break; // guard against wraparound past midnight
            }
        }
    }
}
