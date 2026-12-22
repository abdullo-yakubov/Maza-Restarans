using System.Text.Json;
using Maza.Application.Common;
using StackExchange.Redis;

namespace Maza.Infrastructure.Common;

public class RedisCacheService : ICacheService
{
    private readonly IConnectionMultiplexer _redis;

    public RedisCacheService(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task<T?> GetOrCreateAsync<T>(string key, TimeSpan ttl, Func<Task<T>> factory, CancellationToken ct = default)
    {
        var db = _redis.GetDatabase();
        var cached = await db.StringGetAsync(key);
        if (!cached.IsNullOrEmpty)
        {
            return JsonSerializer.Deserialize<T>((string)cached!);
        }

        var value = await factory();
        var json = JsonSerializer.Serialize(value);
        await db.StringSetAsync(key, json, ttl);
        return value;
    }
}
