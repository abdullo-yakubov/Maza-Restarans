using FluentValidation;
using Maza.Application.Reviews;

namespace Maza.Api.Contracts.Reviews;

public record RatingsDto(short Food, short Service, short Atmosphere, short Price, short Cleanliness);
public record GeoDto(double Lat, double Lng);

public record CreateReviewDto(RatingsDto Ratings, string? Text, string? Purpose, string[]? Tags, GeoDto? Geo, Guid[]? MediaIds);
public record UpdateReviewDto(RatingsDto? Ratings, string? Text, string[]? Tags);
public record ReportReviewDto(string Reason);
public record ReplyReviewDto(string Text);

public class CreateReviewDtoValidator : AbstractValidator<CreateReviewDto>
{
    public CreateReviewDtoValidator()
    {
        RuleFor(x => x.Ratings).NotNull();
        RuleFor(x => x.Ratings.Food).InclusiveBetween((short)1, (short)5).When(x => x.Ratings is not null);
        RuleFor(x => x.Ratings.Service).InclusiveBetween((short)1, (short)5).When(x => x.Ratings is not null);
        RuleFor(x => x.Ratings.Atmosphere).InclusiveBetween((short)1, (short)5).When(x => x.Ratings is not null);
        RuleFor(x => x.Ratings.Price).InclusiveBetween((short)1, (short)5).When(x => x.Ratings is not null);
        RuleFor(x => x.Ratings.Cleanliness).InclusiveBetween((short)1, (short)5).When(x => x.Ratings is not null);
        RuleFor(x => x.Text).MaximumLength(2000);
    }
}

public static class ReviewDtoMapping
{
    public static ReviewRatings ToDomain(this RatingsDto dto) => new(dto.Food, dto.Service, dto.Atmosphere, dto.Price, dto.Cleanliness);

    public static GeoPoint? ToDomain(this GeoDto? dto) => dto is null ? null : new GeoPoint(dto.Lat, dto.Lng);
}
