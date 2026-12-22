namespace Maza.Application.Bookings;

public interface IOrderRepository
{
    Task<bool> VenueExistsPublishedAsync(Guid venueId, CancellationToken ct = default);
    Task<IReadOnlyList<MenuItemPriceInfo>> GetMenuItemsAsync(Guid venueId, IEnumerable<Guid> menuItemIds, CancellationToken ct = default);
    Task<Guid> CreateOrderAsync(
        Guid venueId, Guid userId, string type, string recipientInfoJson, int total,
        IReadOnlyList<(Guid MenuItemId, int Qty, int Price)> items, Guid? paymentId, string status, CancellationToken ct = default);
}
