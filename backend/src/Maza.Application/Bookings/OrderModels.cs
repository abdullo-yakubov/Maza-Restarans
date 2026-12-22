namespace Maza.Application.Bookings;

public record RecipientInfo(string Name, string Phone, string? Address, string? Note);

public record OrderItemRequest(Guid MenuItemId, int Qty);

public record CreateOrderRequest(Guid VenueId, string Type, OrderItemRequest[] Items, RecipientInfo Recipient, string? PaymentProvider = null);

public record OrderCreatedDto(Guid Id, int Total, string Status, DateTimeOffset CreatedAt);

public record MenuItemPriceInfo(Guid Id, Guid VenueId, int Price, bool IsAvailable);
