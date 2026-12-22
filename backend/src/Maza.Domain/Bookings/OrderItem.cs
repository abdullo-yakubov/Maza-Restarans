using Maza.Domain.Menu;

namespace Maza.Domain.Bookings;

public class OrderItem
{
    public long Id { get; set; }
    public Guid OrderId { get; set; }
    public Order? Order { get; set; }
    public Guid MenuItemId { get; set; }
    public MenuItem? MenuItem { get; set; }
    public int Qty { get; set; }
    public int Price { get; set; } // snapshot of MenuItem.Price at order time
}
