using Maza.Application.Notifications;
using Maza.Domain.SystemEntities;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Notifications;

public class NotificationRepository : INotificationRepository
{
    private readonly MazaDbContext _db;

    public NotificationRepository(MazaDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<NotificationDto>> GetMyNotificationsAsync(Guid userId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _db.Notifications.AsNoTracking().Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt);

        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(n => new NotificationDto(n.Id, n.Type, n.Payload, n.IsRead, n.CreatedAt))
            .ToListAsync(ct);

        return new PagedResult<NotificationDto>(total, page, pageSize, items);
    }

    public async Task MarkReadAsync(Guid userId, long notificationId, CancellationToken ct = default)
    {
        var notification = await _db.Notifications.FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId, ct);
        if (notification is null) return;
        notification.IsRead = true;
        await _db.SaveChangesAsync(ct);
    }

    public async Task CreateAsync(Guid userId, string type, string? payload, CancellationToken ct = default)
    {
        _db.Notifications.Add(new Notification { UserId = userId, Type = type, Payload = payload });
        await _db.SaveChangesAsync(ct);
    }

    public async Task RegisterPushTokenAsync(Guid userId, string token, string platform, CancellationToken ct = default)
    {
        var existing = await _db.PushTokens.FirstOrDefaultAsync(t => t.Token == token, ct);
        if (existing is not null)
        {
            existing.UserId = userId;
            existing.Platform = platform;
        }
        else
        {
            _db.PushTokens.Add(new PushToken { UserId = userId, Token = token, Platform = platform });
        }
        await _db.SaveChangesAsync(ct);
    }
}
