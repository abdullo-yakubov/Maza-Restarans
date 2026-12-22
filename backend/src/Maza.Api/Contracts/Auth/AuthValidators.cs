using FluentValidation;

namespace Maza.Api.Contracts.Auth;

public class OtpRequestValidator : AbstractValidator<OtpRequestDto>
{
    public OtpRequestValidator()
    {
        RuleFor(x => x.Phone).Matches(@"^\+992\d{9}$")
            .WithMessage("Phone must be in E.164 format for Tajikistan, e.g. +992XXXXXXXXX.");
    }
}

public class OtpVerifyValidator : AbstractValidator<OtpVerifyDto>
{
    public OtpVerifyValidator()
    {
        RuleFor(x => x.Phone).Matches(@"^\+992\d{9}$");
        RuleFor(x => x.Code).Matches(@"^\d{4,6}$");
    }
}
