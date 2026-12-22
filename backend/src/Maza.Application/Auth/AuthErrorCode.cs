namespace Maza.Application.Auth;

public static class AuthErrorCode
{
    public const string OtpRateLimited = "auth.otp.rate_limited";
    public const string OtpInvalidCode = "auth.otp.invalid_code";
    public const string OtpExpired = "auth.otp.expired";
    public const string OtpTooManyAttempts = "auth.otp.too_many_attempts";
    public const string TokenInvalid = "auth.token.invalid";
    public const string TokenExpired = "auth.token.expired";
    public const string TokenRevoked = "auth.token.revoked";
    public const string OAuthNotImplemented = "auth.oauth.not_implemented";
    public const string OAuthInvalidToken = "auth.oauth.invalid_token";
    public const string OAuthMockDisabled = "auth.oauth.mock_disabled";
}

public class AuthException : Exception
{
    public string Code { get; }

    public AuthException(string code, string message) : base(message)
    {
        Code = code;
    }
}
