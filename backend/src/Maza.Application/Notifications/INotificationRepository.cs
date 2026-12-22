namespace Maza.Application.Notifications;

public record NotificationDto(long Id, string Type, string? Payload, bool IsRead, DateTimeOffset CreatedAt);
public record PagedResult<T>(int TotalCount, int Page, int PageSize, IReadOnlyList<T> Items);

public interface INotificationRepository
{
    Task<PagedResult<NotificationDto>> GetMyNotificationsAsync(Guid userId, int page, int pageSize, CancellationToken ct = default);
    Task MarkReadAsync(Guid userId, long notificationId, CancellationToken ct = default);
    Task CreateAsync(Guid userId, string type, string? payload, CancellationToken ct = default);
    Task RegisterPushTokenAsync(Guid userId, string token, string platform, CancellationToken ct = default);
}
