using System.Security.Claims;
using Maza.Api.Contracts.Manage;
using Maza.Application.Manage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

[ApiController]
[Authorize(Policy = "VenueManager")]
[Route("api/v1/manage")]
public class ManageController : ControllerBase
{
    private readonly ManageService _service;

    public ManageController(ManageService service)
    {
        _service = service;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("venues")]
    public async Task<IActionResult> GetMyVenues(CancellationToken ct)
        => Ok(await _service.GetMyVenuesAsync(CurrentUserId, ct));

    [HttpGet("venues/{id:guid}")]
    public async Task<IActionResult> GetVenue(Guid id, CancellationToken ct)
        => Ok(await _service.GetVenueDetailAsync(CurrentUserId, id, ct));

    [HttpPut("venues/{id:guid}")]
    public async Task<IActionResult> UpdateVenue(Guid id, [FromBody] UpdateVenueProfileDto dto, CancellationToken ct)
    {
        await _service.UpdateVenueProfileAsync(CurrentUserId, id, dto.ToDomain(), ct);
        return NoContent();
    }

    [HttpPut("venues/{id:guid}/occupancy")]
    public async Task<IActionResult> UpdateOccupancy(Guid id, [FromBody] UpdateOccupancyDto dto, CancellationToken ct)
    {
        await _service.UpdateOccupancyAsync(CurrentUserId, id, dto.Status, ct);
        return NoContent();
    }

    [HttpGet("venues/{id:guid}/staff")]
    public async Task<IActionResult> GetStaff(Guid id, CancellationToken ct)
        => Ok(await _service.GetStaffAsync(CurrentUserId, id, ct));

    [HttpPost("venues/{id:guid}/staff")]
    public async Task<IActionResult> AddStaff(Guid id, [FromBody] AddStaffDto dto, CancellationToken ct)
    {
        await _service.AddStaffAsync(CurrentUserId, id, dto.UserId, dto.Role, ct);
        return NoContent();
    }

    [HttpDelete("venues/{id:guid}/staff/{staffId:long}")]
    public async Task<IActionResult> RemoveStaff(Guid id, long staffId, CancellationToken ct)
    {
        await _service.RemoveStaffAsync(CurrentUserId, id, staffId, ct);
        return NoContent();
    }

    [HttpPut("venues/{id:guid}/menu")]
    public async Task<IActionResult> UpdateMenu(Guid id, [FromBody] UpsertMenuDto dto, CancellationToken ct)
    {
        var categories = dto.Categories.Select(c => new MenuCategoryUpsert(
            c.Id, c.NameRu, c.NameTj, c.NameEn, c.SortOrder,
            c.Items.Select(i => new MenuItemUpsert(i.Id, i.Name, i.Description, i.Price, i.DishId, i.PhotoUrl, i.IsAvailable, i.IsHalal)).ToArray()))
            .ToArray();
        await _service.UpsertMenuAsync(CurrentUserId, id, categories, ct);
        return NoContent();
    }

    [HttpPut("venues/{id:guid}/hours")]
    public async Task<IActionResult> UpdateHours(Guid id, [FromBody] UpsertHoursDto dto, CancellationToken ct)
    {
        var hours = dto.Hours.Select(h => new HoursUpsert(h.Weekday, h.OpenTime, h.CloseTime, h.IsRamadan)).ToArray();
        await _service.UpsertHoursAsync(CurrentUserId, id, hours, ct);
        return NoContent();
    }

    [HttpGet("venues/{id:guid}/media")]
    public async Task<IActionResult> GetMedia(Guid id, CancellationToken ct)
        => Ok(await _service.GetMediaAsync(CurrentUserId, id, ct));

    [HttpPost("venues/{id:guid}/media")]
    [RequestSizeLimit(60 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadMedia(Guid id, IFormFile file, CancellationToken ct)
    {
        using var stream = file.OpenReadStream();
        var media = await _service.UploadMediaAsync(CurrentUserId, id, file.FileName, file.ContentType, file.Length, stream, ct);
        return Ok(media);
    }

    [HttpDelete("venues/{id:guid}/media/{mediaId:long}")]
    public async Task<IActionResult> DeleteMedia(Guid id, long mediaId, CancellationToken ct)
    {
        await _service.DeleteMediaAsync(CurrentUserId, id, mediaId, ct);
        return NoContent();
    }

    [HttpPost("venues/{id:guid}/media/{mediaId:long}/cover")]
    public async Task<IActionResult> SetCover(Guid id, long mediaId, CancellationToken ct)
    {
        await _service.SetCoverMediaAsync(CurrentUserId, id, mediaId, ct);
        return NoContent();
    }

    [HttpGet("venues/{id:guid}/reviews")]
    public async Task<IActionResult> GetReviews(Guid id, [FromQuery] string? status, CancellationToken ct)
        => Ok(await _service.GetVenueReviewsAsync(CurrentUserId, id, status, ct));

    [HttpPost("reviews/{reviewId:guid}/reply")]
    public async Task<IActionResult> ReplyToReview(Guid reviewId, [FromBody] ReplyDto dto, CancellationToken ct)
    {
        await _service.ReplyToReviewAsync(CurrentUserId, reviewId, dto.Text, ct);
        return NoContent();
    }

    [HttpGet("venues/{id:guid}/stats")]
    public async Task<IActionResult> GetStats(Guid id, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] int? days, CancellationToken ct)
    {
        var toDate = to ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var fromDate = from ?? toDate.AddDays(-(days ?? 30));
        return Ok(await _service.GetStatsAsync(CurrentUserId, id, fromDate, toDate, ct));
    }

    [HttpGet("venues/{id:guid}/vacancies")]
    public async Task<IActionResult> GetVacancies(Guid id, CancellationToken ct)
        => Ok(await _service.GetVacanciesAsync(CurrentUserId, id, ct));

    [HttpPost("venues/{id:guid}/vacancies")]
    public async Task<IActionResult> CreateVacancy(Guid id, [FromBody] VacancyRequestDto dto, CancellationToken ct)
    {
        var result = await _service.CreateVacancyAsync(CurrentUserId, id, new UpsertVacancyRequest(dto.Position, dto.Description, dto.Salary, dto.Contact, dto.Status), ct);
        return CreatedAtAction(nameof(GetVacancies), new { id }, result);
    }

    [HttpPut("venues/{id:guid}/vacancies/{vacancyId:long}")]
    public async Task<IActionResult> UpdateVacancy(Guid id, long vacancyId, [FromBody] VacancyRequestDto dto, CancellationToken ct)
    {
        await _service.UpdateVacancyAsync(CurrentUserId, id, vacancyId, new UpsertVacancyRequest(dto.Position, dto.Description, dto.Salary, dto.Contact, dto.Status), ct);
        return NoContent();
    }

    [HttpDelete("venues/{id:guid}/vacancies/{vacancyId:long}")]
    public async Task<IActionResult> DeleteVacancy(Guid id, long vacancyId, CancellationToken ct)
    {
        await _service.DeleteVacancyAsync(CurrentUserId, id, vacancyId, ct);
        return NoContent();
    }

    [HttpGet("venues/{id:guid}/subscription")]
    public async Task<IActionResult> GetSubscription(Guid id, CancellationToken ct)
        => Ok(await _service.GetSubscriptionAsync(CurrentUserId, id, ct));

    [HttpGet("venues/{id:guid}/campaigns")]
    public async Task<IActionResult> GetCampaigns(Guid id, CancellationToken ct)
        => Ok(await _service.GetCampaignsAsync(CurrentUserId, id, ct));

    [HttpPost("venues/{id:guid}/campaigns")]
    public async Task<IActionResult> CreateCampaign(Guid id, [FromBody] CampaignRequestDto dto, CancellationToken ct)
    {
        var result = await _service.CreateCampaignAsync(CurrentUserId, id, dto.ToDomain(), ct);
        return Ok(result);
    }

    [HttpDelete("venues/{id:guid}/campaigns/{campaignId:long}")]
    public async Task<IActionResult> CancelCampaign(Guid id, long campaignId, CancellationToken ct)
    {
        await _service.CancelCampaignAsync(CurrentUserId, id, campaignId, ct);
        return NoContent();
    }

    [HttpGet("venues/{id:guid}/bookings")]
    public async Task<IActionResult> GetVenueBookings(Guid id, [FromQuery] string? status, CancellationToken ct)
        => Ok(await _service.GetVenueBookingsAsync(CurrentUserId, id, status, ct));

    [HttpPost("venues/{id:guid}/bookings/{bookingId:guid}/status")]
    public async Task<IActionResult> UpdateBookingStatus(Guid id, Guid bookingId, [FromBody] UpdateBookingStatusDto dto, CancellationToken ct)
    {
        await _service.UpdateBookingStatusAsync(CurrentUserId, id, bookingId, dto.Status, ct);
        return NoContent();
    }

    [HttpGet("venues/{id:guid}/availability-blocks")]
    public async Task<IActionResult> GetAvailabilityBlocks(Guid id, CancellationToken ct)
        => Ok(await _service.GetAvailabilityBlocksAsync(CurrentUserId, id, ct));

    [HttpPost("venues/{id:guid}/availability-blocks")]
    public async Task<IActionResult> CreateAvailabilityBlock(Guid id, [FromBody] CreateAvailabilityBlockDto dto, CancellationToken ct)
    {
        var blockId = await _service.CreateAvailabilityBlockAsync(CurrentUserId, id, dto.ToDomain(), ct);
        return CreatedAtAction(nameof(GetAvailabilityBlocks), new { id }, new { id = blockId });
    }

    [HttpDelete("venues/{id:guid}/availability-blocks/{blockId:long}")]
    public async Task<IActionResult> DeleteAvailabilityBlock(Guid id, long blockId, CancellationToken ct)
    {
        await _service.DeleteAvailabilityBlockAsync(CurrentUserId, id, blockId, ct);
        return NoContent();
    }

    [HttpGet("venues/{id:guid}/banquet-requests")]
    public async Task<IActionResult> GetVenueBanquetRequests(Guid id, [FromQuery] string? status, CancellationToken ct)
        => Ok(await _service.GetVenueBanquetRequestsAsync(CurrentUserId, id, status, ct));

    [HttpPost("venues/{id:guid}/banquet-requests/{requestId:guid}/status")]
    public async Task<IActionResult> UpdateBanquetRequestStatus(Guid id, Guid requestId, [FromBody] UpdateBookingStatusDto dto, CancellationToken ct)
    {
        await _service.UpdateBanquetRequestStatusAsync(CurrentUserId, id, requestId, dto.Status, ct);
        return NoContent();
    }

    [HttpGet("venues/{id:guid}/promotions")]
    public async Task<IActionResult> GetPromotions(Guid id, CancellationToken ct)
        => Ok(await _service.GetPromotionsAsync(CurrentUserId, id, ct));

    [HttpPost("venues/{id:guid}/promotions")]
    public async Task<IActionResult> CreatePromotion(Guid id, [FromBody] PromotionRequestDto dto, CancellationToken ct)
        => Ok(await _service.CreatePromotionAsync(CurrentUserId, id, dto.ToDomain(), ct));

    [HttpPut("venues/{id:guid}/promotions/{promotionId:long}")]
    public async Task<IActionResult> UpdatePromotion(Guid id, long promotionId, [FromBody] PromotionRequestDto dto, CancellationToken ct)
    {
        await _service.UpdatePromotionAsync(CurrentUserId, id, promotionId, dto.ToDomain(), ct);
        return NoContent();
    }

    [HttpDelete("venues/{id:guid}/promotions/{promotionId:long}")]
    public async Task<IActionResult> DeletePromotion(Guid id, long promotionId, CancellationToken ct)
    {
        await _service.DeletePromotionAsync(CurrentUserId, id, promotionId, ct);
        return NoContent();
    }
}
