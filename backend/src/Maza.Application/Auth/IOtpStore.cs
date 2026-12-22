namespace Maza.Application.Auth;

public enum OtpRequestStatus { Created, RateLimited }
public enum OtpVerifyStatus { Valid, InvalidCode, Expired, TooManyAttempts }

public record OtpRequestResult(OtpRequestStatus Status, string? Code = null, int TtlSeconds = 0);
public record OtpVerifyResult(OtpVerifyStatus Status);

public interface IOtpStore
{
    Task<OtpRequestResult> RequestAsync(string phone, CancellationToken ct = default);
    Task<OtpVerifyResult> VerifyAsync(string phone, string code, CancellationToken ct = default);
}
