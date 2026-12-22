namespace Maza.Application.Bookings;

public record CreateBanquetRequest(Guid VenueId, string Occasion, int Guests, DateOnly EventDate, int? Budget, string[]? Needs);

public record BanquetRequestDto(
    Guid Id, Guid VenueId, string VenueName, string Occasion, int Guests, DateOnly EventDate,
    int? Budget, string[] Needs, string Status, DateTimeOffset CreatedAt);
