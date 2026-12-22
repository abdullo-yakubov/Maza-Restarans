using Maza.Application.Bookings;
using Maza.Domain.Bookings;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Bookings;

public class OrderRepository : IOrderRepository
{
    private readonly MazaDbContext _db;

    public OrderRepository(MazaDbContext db)
    {
        _db = db;
    }

    public Task<bool> VenueExistsPublishedAsync(Guid venueId, CancellationToken ct = default)
        => _db.Venues.AnyAsync(v => v.Id == venueId && v.Status == "published", ct);

    public async Task<IReadOnlyList<MenuItemPriceInfo>> GetMenuItemsAsync(Guid venueId, IEnumerable<Guid> menuItemIds, CancellationToken ct = default)
    {
        var ids = menuItemIds.ToArray();
        return await _db.MenuItems
            .Where(m => m.VenueId == venueId && ids.Contains(m.Id))
            .Select(m => new MenuItemPriceInfo(m.Id, m.VenueId, m.Price, m.IsAvailable))
            .ToListAsync(ct);
    }

    public async Task<Guid> CreateOrderAsync(
        Guid venueId, Guid userId, string type, string recipientInfoJson, int total,
        IReadOnlyList<(Guid MenuItemId, int Qty, int Price)> items, Guid? paymentId, string status, CancellationToken ct = default)
    {
        var order = new Order
        {
            VenueId = venueId,
            UserId = userId,
            Type = type,
            RecipientInfoJson = recipientInfoJson,
            Total = total,
            PaymentId = paymentId,
            Status = status,
        };

        foreach (var item in items)
        {
            order.Items.Add(new OrderItem { MenuItemId = item.MenuItemId, Qty = item.Qty, Price = item.Price });
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);
        return order.Id;
    }
}
