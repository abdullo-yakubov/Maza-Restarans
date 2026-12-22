using System.Text.Json;
using Maza.Application.Payments;

namespace Maza.Application.Bookings;

public class OrderService
{
    private readonly IOrderRepository _repository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IPaymentProviderResolver _paymentProviderResolver;

    public OrderService(IOrderRepository repository, IPaymentRepository paymentRepository, IPaymentProviderResolver paymentProviderResolver)
    {
        _repository = repository;
        _paymentRepository = paymentRepository;
        _paymentProviderResolver = paymentProviderResolver;
    }

    public async Task<OrderCreatedDto> CreateOrderAsync(Guid userId, CreateOrderRequest request, CancellationToken ct = default)
    {
        if (request.Items.Length == 0)
        {
            throw new OrderException(OrderErrorCode.EmptyOrder, "An order must contain at least one item.");
        }

        if (!await _repository.VenueExistsPublishedAsync(request.VenueId, ct))
        {
            throw new OrderException(OrderErrorCode.VenueNotFound, "Venue not found or not published.");
        }

        var menuItemIds = request.Items.Select(i => i.MenuItemId).Distinct().ToArray();
        var menuItems = await _repository.GetMenuItemsAsync(request.VenueId, menuItemIds, ct);
        var byId = menuItems.ToDictionary(m => m.Id);

        var lines = new List<(Guid MenuItemId, int Qty, int Price)>();
        var total = 0;
        foreach (var item in request.Items)
        {
            if (!byId.TryGetValue(item.MenuItemId, out var menuItem) || !menuItem.IsAvailable || item.Qty <= 0)
            {
                throw new OrderException(OrderErrorCode.InvalidMenuItem, $"Menu item {item.MenuItemId} is invalid, unavailable, or not part of this venue's menu.");
            }
            lines.Add((item.MenuItemId, item.Qty, menuItem.Price));
            total += menuItem.Price * item.Qty;
        }

        var paymentProvider = _paymentProviderResolver.Resolve(request.PaymentProvider);
        var initiation = await paymentProvider.InitiateAsync(userId, total, "TJS", ct);
        var paymentId = await _paymentRepository.CreateAsync(userId, total, "TJS", paymentProvider.ProviderCode, initiation.ProviderRef, initiation.Status, ct);
        var orderStatus = initiation.Status == "succeeded" ? "paid" : "pending";

        var recipientJson = JsonSerializer.Serialize(request.Recipient);
        var orderId = await _repository.CreateOrderAsync(request.VenueId, userId, request.Type, recipientJson, total, lines, paymentId, orderStatus, ct);

        return new OrderCreatedDto(orderId, total, orderStatus, DateTimeOffset.UtcNow);
    }
}
