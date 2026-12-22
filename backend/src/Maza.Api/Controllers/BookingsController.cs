using System.Security.Claims;
using FluentValidation;
using Maza.Api.Contracts.Bookings;
using Maza.Api.Infrastructure;
using Maza.Application.Bookings;
using Maza.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

[ApiController]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly BookingService _bookingService;
    private readonly BanquetService _banquetService;
    private readonly OrderService _orderService;
    private readonly IValidator<CreateBookingDto> _createBookingValidator;
    private readonly IValidator<CreateBanquetDto> _createBanquetValidator;
    private readonly IValidator<CreateOrderDto> _createOrderValidator;
    private readonly IAnalyticsTracker _analyticsTracker;

    public BookingsController(
        BookingService bookingService,
        BanquetService banquetService,
        OrderService orderService,
        IValidator<CreateBookingDto> createBookingValidator,
        IValidator<CreateBanquetDto> createBanquetValidator,
        IValidator<CreateOrderDto> createOrderValidator,
        IAnalyticsTracker analyticsTracker)
    {
        _bookingService = bookingService;
        _banquetService = banquetService;
        _orderService = orderService;
        _createBookingValidator = createBookingValidator;
        _createBanquetValidator = createBanquetValidator;
        _createOrderValidator = createOrderValidator;
        _analyticsTracker = analyticsTracker;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("api/v1/bookings")]
    public async Task<ActionResult<BookingCreatedDto>> CreateBooking([FromBody] CreateBookingDto dto, CancellationToken ct)
    {
        await _createBookingValidator.ValidateAndThrowAsync(dto, ct);
        var result = await _bookingService.CreateBookingAsync(CurrentUserId, dto.ToDomain(), ct);
        _analyticsTracker.Track(AnalyticsEventTypes.Booking, HttpContext.GetAnalyticsSessionId(), CurrentUserId, dto.VenueId);
        return CreatedAtAction(nameof(GetMyBookings), null, result);
    }

    [HttpGet("api/v1/venues/{venueId:guid}/availability")]
    [AllowAnonymous]
    public async Task<ActionResult<AvailabilityDto>> GetAvailability(Guid venueId, [FromQuery] DateOnly date, CancellationToken ct)
        => Ok(await _bookingService.GetAvailabilityAsync(venueId, date, ct));

    [HttpGet("api/v1/bookings/me")]
    public async Task<ActionResult<IReadOnlyList<BookingDto>>> GetMyBookings(CancellationToken ct)
        => Ok(await _bookingService.GetMyBookingsAsync(CurrentUserId, ct));

    [HttpPost("api/v1/bookings/{id:guid}/cancel")]
    public async Task<IActionResult> CancelBooking(Guid id, CancellationToken ct)
    {
        await _bookingService.CancelBookingAsync(id, CurrentUserId, ct);
        return NoContent();
    }

    [HttpPost("api/v1/banquets")]
    public async Task<ActionResult<object>> CreateBanquet([FromBody] CreateBanquetDto dto, CancellationToken ct)
    {
        await _createBanquetValidator.ValidateAndThrowAsync(dto, ct);
        var id = await _banquetService.CreateRequestAsync(CurrentUserId, dto.ToDomain(), ct);
        _analyticsTracker.Track(AnalyticsEventTypes.Booking, HttpContext.GetAnalyticsSessionId(), CurrentUserId, dto.VenueId, "{\"subtype\":\"banquet\"}");
        return CreatedAtAction(nameof(GetMyBanquets), null, new { id });
    }

    [HttpGet("api/v1/banquets/me")]
    public async Task<ActionResult<IReadOnlyList<BanquetRequestDto>>> GetMyBanquets(CancellationToken ct)
        => Ok(await _banquetService.GetMyRequestsAsync(CurrentUserId, ct));

    [HttpPost("api/v1/orders")]
    public async Task<ActionResult<OrderCreatedDto>> CreateOrder([FromBody] CreateOrderDto dto, CancellationToken ct)
    {
        await _createOrderValidator.ValidateAndThrowAsync(dto, ct);
        var result = await _orderService.CreateOrderAsync(CurrentUserId, dto.ToDomain(), ct);
        return CreatedAtAction(nameof(CreateOrder), new { id = result.Id }, result);
    }
}
