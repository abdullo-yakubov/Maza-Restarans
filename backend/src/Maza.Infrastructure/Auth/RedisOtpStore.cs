using Maza.Application.Auth;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Maza.Infrastructure.Auth;

public class RedisOtpStore : IOtpStore
{
    private const int CodeTtlSeconds = 300;
    private const int MaxAttempts = 5;
    private const int CooldownSeconds = 60;
    private const int MaxRequestsPerHour = 5;

    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<RedisOtpStore> _logger;

    public RedisOtpStore(IConnectionMultiplexer redis, ILogger<RedisOtpStore> logger)
    {
        _redis = redis;
        _logger = logger;
    }

    private static string CodeKey(string phone) => $"otp:{phone}:code";
    private static string AttemptsKey(string phone) => $"otp:{phone}:attempts";
    private static string CooldownKey(string phone) => $"otp:{phone}:cooldown";
    private static string HourlyKey(string phone) => $"otp:{phone}:hourly";

    public async Task<OtpRequestResult> RequestAsync(string phone, CancellationToken ct = default)
    {
        var db = _redis.GetDatabase();

        if (await db.KeyExistsAsync(CooldownKey(phone)))
        {
            return new OtpRequestResult(OtpRequestStatus.RateLimited);
        }

        var hourlyCount = await db.StringIncrementAsync(HourlyKey(phone));
        if (hourlyCount == 1)
        {
            await db.KeyExpireAsync(HourlyKey(phone), TimeSpan.FromHours(1));
        }
        if (hourlyCount > MaxRequestsPerHour)
        {
            return new OtpRequestResult(OtpRequestStatus.RateLimited);
        }

        var code = Random.Shared.Next(0, 1000000).ToString("D6");

        await db.StringSetAsync(CodeKey(phone), code, TimeSpan.FromSeconds(CodeTtlSeconds));
        await db.KeyDeleteAsync(AttemptsKey(phone));
        await db.StringSetAsync(CooldownKey(phone), "1", TimeSpan.FromSeconds(CooldownSeconds));

        return new OtpRequestResult(OtpRequestStatus.Created, code, CodeTtlSeconds);
    }

    public async Task<OtpVerifyResult> VerifyAsync(string phone, string code, CancellationToken ct = default)
    {
        var db = _redis.GetDatabase();

        var stored = await db.StringGetAsync(CodeKey(phone));
        if (stored.IsNullOrEmpty)
        {
            return new OtpVerifyResult(OtpVerifyStatus.Expired);
        }

        var attempts = await db.StringIncrementAsync(AttemptsKey(phone));
        await db.KeyExpireAsync(AttemptsKey(phone), TimeSpan.FromSeconds(CodeTtlSeconds));

        if (attempts > MaxAttempts)
        {
            await db.KeyDeleteAsync(CodeKey(phone));
            return new OtpVerifyResult(OtpVerifyStatus.TooManyAttempts);
        }

        if (stored != code)
        {
            return new OtpVerifyResult(OtpVerifyStatus.InvalidCode);
        }

        await db.KeyDeleteAsync(CodeKey(phone));
        await db.KeyDeleteAsync(AttemptsKey(phone));
        return new OtpVerifyResult(OtpVerifyStatus.Valid);
    }
}
