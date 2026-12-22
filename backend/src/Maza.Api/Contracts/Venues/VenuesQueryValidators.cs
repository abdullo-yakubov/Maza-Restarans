using FluentValidation;

namespace Maza.Api.Contracts.Venues;

public class VenuesQueryParamsValidator : AbstractValidator<VenuesQueryParams>
{
    public VenuesQueryParamsValidator()
    {
        RuleFor(x => x.PageSize).InclusiveBetween(1, 50);
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.Radius).LessThanOrEqualTo(50000).When(x => x.Radius is not null);
        RuleFor(x => x.PriceLevel).InclusiveBetween((short)1, (short)4).When(x => x.PriceLevel is not null);
        RuleFor(x => x.Sort)
            .Must(s => string.IsNullOrEmpty(s) || new[] { "popularity", "price_asc", "price_desc", "new", "distance", "rating" }.Contains(s))
            .WithMessage("Invalid sort value.");
        RuleFor(x => x)
            .Must(x => x.Sort != "distance" || (x.Lat is not null && x.Lng is not null))
            .WithMessage("sort=distance requires lat and lng.");
    }
}

public class VenuesMapQueryParamsValidator : AbstractValidator<VenuesMapQueryParams>
{
    public VenuesMapQueryParamsValidator()
    {
        RuleFor(x => x.MinLat).LessThan(x => x.MaxLat);
        RuleFor(x => x.MinLng).LessThan(x => x.MaxLng);
        RuleFor(x => x.PriceLevel).InclusiveBetween((short)1, (short)4).When(x => x.PriceLevel is not null);
    }
}
