using FluentValidation;
using Maza.Application.Bookings;

namespace Maza.Api.Contracts.Bookings;

public record CreateBookingDto(Guid VenueId, DateOnly Date, TimeOnly Time, int Guests, string? Note, bool RequestPrepayment, int? PrepaymentAmount, string? PaymentProvider = null, int? PointsToRedeem = null);
public record CreateBanquetDto(Guid VenueId, string Occasion, int Guests, DateOnly Date, int? Budget, string[]? Needs);
public record OrderItemDto(Guid MenuItemId, int Qty);
public record RecipientInfoDto(string Name, string Phone, string? Address, string? Note);
public record CreateOrderDto(Guid VenueId, string Type, OrderItemDto[] Items, RecipientInfoDto Recipient, string? PaymentProvider = null);

public class CreateBookingDtoValidator : AbstractValidator<CreateBookingDto>
{
    public CreateBookingDtoValidator()
    {
        RuleFor(x => x.VenueId).NotEmpty();
        RuleFor(x => x.Date).Must(d => d >= DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage("Date must not be in the past.");
        RuleFor(x => x.Guests).InclusiveBetween(1, 500);
        RuleFor(x => x.Note).MaximumLength(500);
        RuleFor(x => x.PrepaymentAmount).GreaterThan(0).When(x => x.RequestPrepayment);
        RuleFor(x => x.PaymentProvider).Must(p => p is null or "alif_mobi" or "korti_milli" or "fake")
            .WithMessage("PaymentProvider must be one of: alif_mobi, korti_milli, fake.")
            .When(x => x.RequestPrepayment);
        RuleFor(x => x.PointsToRedeem).GreaterThan(0).When(x => x.PointsToRedeem is not null);
    }
}

public class CreateBanquetDtoValidator : AbstractValidator<CreateBanquetDto>
{
    public CreateBanquetDtoValidator()
    {
        RuleFor(x => x.VenueId).NotEmpty();
        RuleFor(x => x.Occasion).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Guests).InclusiveBetween(1, 2000);
        RuleFor(x => x.Date).Must(d => d >= DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage("Date must not be in the past.");
        RuleFor(x => x.Budget).GreaterThan(0).When(x => x.Budget is not null);
    }
}

public class CreateOrderDtoValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderDtoValidator()
    {
        RuleFor(x => x.VenueId).NotEmpty();
        RuleFor(x => x.Type).Must(t => t is "delivery" or "pickup").WithMessage("Type must be 'delivery' or 'pickup'.");
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.MenuItemId).NotEmpty();
            item.RuleFor(i => i.Qty).GreaterThan(0);
        });
        RuleFor(x => x.Recipient).NotNull();
        RuleFor(x => x.Recipient.Name).NotEmpty().When(x => x.Recipient is not null);
        RuleFor(x => x.Recipient.Phone).NotEmpty().When(x => x.Recipient is not null);
        RuleFor(x => x.PaymentProvider).Must(p => p is null or "alif_mobi" or "korti_milli" or "fake")
            .WithMessage("PaymentProvider must be one of: alif_mobi, korti_milli, fake.");
    }
}

public static class BookingDtoMapping
{
    public static CreateBookingRequest ToDomain(this CreateBookingDto dto) =>
        new(dto.VenueId, dto.Date, dto.Time, dto.Guests, dto.Note, dto.RequestPrepayment, dto.PrepaymentAmount, dto.PaymentProvider, dto.PointsToRedeem);

    public static CreateBanquetRequest ToDomain(this CreateBanquetDto dto) =>
        new(dto.VenueId, dto.Occasion, dto.Guests, dto.Date, dto.Budget, dto.Needs);

    public static CreateOrderRequest ToDomain(this CreateOrderDto dto) =>
        new(dto.VenueId, dto.Type, dto.Items.Select(i => new OrderItemRequest(i.MenuItemId, i.Qty)).ToArray(),
            new RecipientInfo(dto.Recipient.Name, dto.Recipient.Phone, dto.Recipient.Address, dto.Recipient.Note), dto.PaymentProvider);
}
