namespace Maza.Application.Reviews;

public static class ReviewErrorCode
{
    public const string NotFound = "review.not_found";
    public const string Forbidden = "review.forbidden";
    public const string VenueNotFound = "review.venue_not_found";
    public const string AlreadyReviewed = "review.already_reviewed";
    public const string ManagerCannotReview = "review.manager_cannot_review";
    public const string EditWindowExpired = "review.edit_window_expired";
    public const string InvalidMedia = "review.invalid_media";
}

public class ReviewException : Exception
{
    public string Code { get; }

    public ReviewException(string code, string message) : base(message)
    {
        Code = code;
    }
}
