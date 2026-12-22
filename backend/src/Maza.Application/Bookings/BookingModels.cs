namespace Maza.Application.Bookings;

public record CreateBookingRequest(Guid VenueId, DateOnly Date, TimeOnly Time, int Guests, string? Note, bool RequestPrepayment, int? PrepaymentAmount, string? PaymentProvider = null, int? PointsToRedeem = null);

public record BookingCreatedDto(Guid Id, string Status, int? PrepaymentAmount, DateTimeOffset CreatedAt, int PointsRedeemed = 0);

public record BookingDto(
    Guid Id, Guid VenueId, string VenueName, DateOnly Date, TimeOnly Time, int Guests, string Status,
    int? PrepaymentAmount, string? PaymentStatus, string? Note, DateTimeOffset CreatedAt);

public record OwnedBookingInfo(Guid Id, Guid VenueId, Guid UserId, string Status, DateOnly BookingDate, TimeOnly BookingTime, int? PrepaymentAmount, Guid? PaymentId);

public record AvailabilitySlotDto(TimeOnly Time, bool Available, int RemainingCapacity);

public record AvailabilityDto(Guid VenueId, DateOnly Date, IReadOnlyList<AvailabilitySlotDto> Slots);
