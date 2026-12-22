using FluentValidation;
using Maza.Application.Auth;
using Maza.Application.Bookings;
using Maza.Application.Common;
using Maza.Application.Media;
using Maza.Application.Reviews;
using Maza.Application.Users;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Maza.Api.Infrastructure;

public class AppExceptionHandler(ILogger<AppExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, code, message) = exception switch
        {
            AuthException auth => (StatusForAuthCode(auth.Code), auth.Code, auth.Message),
            UserProfileException up => (up.Code == "user.not_found" ? 404 : 400, up.Code, up.Message),
            MediaValidationException mv => (400, "media.validation_failed", mv.Message),
            ReviewException re => (StatusForReviewCode(re.Code), re.Code, re.Message),
            BookingException be => (StatusForBookingCode(be.Code), be.Code, be.Message),
            BanquetException bqe => (StatusForBanquetCode(bqe.Code), bqe.Code, bqe.Message),
            OrderException oe => (StatusForOrderCode(oe.Code), oe.Code, oe.Message),
            ForbiddenException fe => (403, fe.Code, fe.Message),
            ValidationException ve => (400, "validation.failed", string.Join("; ", ve.Errors.Select(e => e.ErrorMessage))),
            _ => (500, "server.error", "An unexpected error occurred."),
        };

        if (status >= 500)
        {
            logger.LogError(exception, "Unhandled exception ({Code}) on {Method} {Path}", code, httpContext.Request.Method, httpContext.Request.Path);
        }

        var localizedMessage = ErrorLocalization.Resolve(code, httpContext.Request.Headers.AcceptLanguage.ToString(), message);

        var problem = new ProblemDetails
        {
            Status = status,
            Title = localizedMessage,
            Type = $"https://maza.app/errors/{code}",
            Extensions = { ["code"] = code },
        };

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }

    private static int StatusForAuthCode(string code) => code switch
    {
        AuthErrorCode.OtpRateLimited => 429,
        AuthErrorCode.OtpInvalidCode or AuthErrorCode.OtpExpired or AuthErrorCode.OtpTooManyAttempts => 400,
        AuthErrorCode.TokenInvalid or AuthErrorCode.TokenExpired or AuthErrorCode.TokenRevoked => 401,
        AuthErrorCode.OAuthNotImplemented => 501,
        AuthErrorCode.OAuthInvalidToken => 401,
        AuthErrorCode.OAuthMockDisabled => 403,
        _ => 400,
    };

    private static int StatusForReviewCode(string code) => code switch
    {
        ReviewErrorCode.NotFound => 404,
        ReviewErrorCode.Forbidden => 403,
        _ => 400,
    };

    private static int StatusForBookingCode(string code) => code switch
    {
        BookingErrorCode.VenueNotFound or BookingErrorCode.NotFound => 404,
        BookingErrorCode.SlotUnavailable or BookingErrorCode.DateBlocked or BookingErrorCode.InvalidTransition => 409,
        _ => 400,
    };

    private static int StatusForBanquetCode(string code) => code switch
    {
        BanquetErrorCode.VenueNotFound or BanquetErrorCode.NotFound => 404,
        BanquetErrorCode.InvalidTransition => 409,
        _ => 400,
    };

    private static int StatusForOrderCode(string code) => code switch
    {
        OrderErrorCode.VenueNotFound => 404,
        _ => 400,
    };
}
