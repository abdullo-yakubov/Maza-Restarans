using Maza.Application.Bookings;
using Maza.Application.Common;
using Maza.Application.Media;
using Maza.Application.Reviews;

namespace Maza.Application.Manage;

public class ManageService
{
    private readonly IManageRepository _repository;
    private readonly IMediaAssetRepository _mediaAssetRepository;
    private readonly IFileStorage _fileStorage;
    private readonly ReviewService _reviewService;

    public ManageService(IManageRepository repository, IMediaAssetRepository mediaAssetRepository, IFileStorage fileStorage, ReviewService reviewService)
    {
        _repository = repository;
        _mediaAssetRepository = mediaAssetRepository;
        _fileStorage = fileStorage;
        _reviewService = reviewService;
    }

    private async Task EnsureOwnsVenueAsync(Guid userId, Guid venueId, CancellationToken ct)
    {
        if (!await _repository.UserOwnsVenueAsync(userId, venueId, ct))
        {
            throw new ForbiddenException("manage.forbidden", "You do not manage this venue.");
        }
    }

    public Task<IReadOnlyList<ManageVenueListItemDto>> GetMyVenuesAsync(Guid userId, CancellationToken ct = default)
        => _repository.GetMyVenuesAsync(userId, ct);

    public async Task<ManageVenueDetailDto> GetVenueDetailAsync(Guid userId, Guid venueId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.GetVenueDetailAsync(venueId, ct) ?? throw new ForbiddenException("manage.forbidden", "Venue not found.");
    }

    public async Task UpdateVenueProfileAsync(Guid userId, Guid venueId, UpdateVenueProfileRequest request, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        await _repository.UpdateVenueProfileAsync(venueId, request, ct);
    }

    private static readonly string[] AllowedOccupancyStatuses = ["free", "busy", "full"];

    /// <summary>Manager self-reports current occupancy ("свободно/много народу/нет мест") — see ТЗ section 3.3.</summary>
    public async Task UpdateOccupancyAsync(Guid userId, Guid venueId, string status, CancellationToken ct = default)
    {
        if (!AllowedOccupancyStatuses.Contains(status))
        {
            throw new ArgumentException($"Occupancy status must be one of: {string.Join(", ", AllowedOccupancyStatuses)}.");
        }

        await EnsureOwnsVenueAsync(userId, venueId, ct);
        await _repository.UpdateOccupancyAsync(venueId, status, ct);
    }

    private async Task EnsureIsOwnerAsync(Guid userId, Guid venueId, CancellationToken ct)
    {
        if (!await _repository.UserIsOwnerAsync(userId, venueId, ct))
        {
            throw new ForbiddenException("manage.forbidden", "Only the venue owner can manage staff.");
        }
    }

    /// <summary>Owner-only: list/add/remove additional staff with manage-cabinet access — see ТЗ section 4.7 venue_staff.</summary>
    public async Task<IReadOnlyList<VenueStaffDto>> GetStaffAsync(Guid userId, Guid venueId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.GetStaffAsync(venueId, ct);
    }

    public async Task AddStaffAsync(Guid userId, Guid venueId, Guid staffUserId, string role, CancellationToken ct = default)
    {
        await EnsureIsOwnerAsync(userId, venueId, ct);
        if (role != "manager" && role != "owner")
        {
            throw new ArgumentException("Role must be 'manager' or 'owner'.");
        }
        if (!await _repository.AddStaffAsync(venueId, staffUserId, role, ct))
        {
            throw new ForbiddenException("manage.not_found", "User not found.");
        }
    }

    public async Task RemoveStaffAsync(Guid userId, Guid venueId, long staffId, CancellationToken ct = default)
    {
        await EnsureIsOwnerAsync(userId, venueId, ct);
        await _repository.RemoveStaffAsync(venueId, staffId, ct);
    }

    public async Task UpsertMenuAsync(Guid userId, Guid venueId, MenuCategoryUpsert[] categories, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        await _repository.UpsertMenuAsync(venueId, categories, ct);
    }

    public async Task UpsertHoursAsync(Guid userId, Guid venueId, HoursUpsert[] hours, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        await _repository.UpsertHoursAsync(venueId, hours, ct);
    }

    public async Task<ManageMediaDto[]> UploadMediaAsync(Guid userId, Guid venueId, string fileName, string contentType, long length, Stream content, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        if (length > 50 * 1024 * 1024)
        {
            throw new MediaValidationException("File exceeds the maximum size of 50MB.");
        }
        var type = contentType.StartsWith("video") ? "video" : "photo";
        var saved = await _fileStorage.SaveAsync(content, fileName, contentType, type, ct);
        return await _repository.AddMediaAsync(venueId, type, saved.Url, ct);
    }

    public async Task<ManageMediaDto[]> GetMediaAsync(Guid userId, Guid venueId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.GetMediaAsync(venueId, ct);
    }

    public async Task DeleteMediaAsync(Guid userId, Guid venueId, long mediaId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        await _repository.DeleteMediaAsync(venueId, mediaId, ct);
    }

    public async Task SetCoverMediaAsync(Guid userId, Guid venueId, long mediaId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        await _repository.SetCoverMediaAsync(venueId, mediaId, ct);
    }

    public async Task<IReadOnlyList<VacancyDto>> GetVacanciesAsync(Guid userId, Guid venueId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.GetVacanciesAsync(venueId, ct);
    }

    public async Task<VacancyDto> CreateVacancyAsync(Guid userId, Guid venueId, UpsertVacancyRequest request, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.CreateVacancyAsync(venueId, request, ct);
    }

    public async Task UpdateVacancyAsync(Guid userId, Guid venueId, long vacancyId, UpsertVacancyRequest request, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        if (!await _repository.UpdateVacancyAsync(venueId, vacancyId, request, ct))
        {
            throw new ForbiddenException("manage.forbidden", "Vacancy not found for this venue.");
        }
    }

    public async Task DeleteVacancyAsync(Guid userId, Guid venueId, long vacancyId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        if (!await _repository.DeleteVacancyAsync(venueId, vacancyId, ct))
        {
            throw new ForbiddenException("manage.forbidden", "Vacancy not found for this venue.");
        }
    }

    public async Task<SubscriptionDto> GetSubscriptionAsync(Guid userId, Guid venueId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.GetSubscriptionAsync(venueId, ct);
    }

    public async Task<CampaignDto> CreateCampaignAsync(Guid userId, Guid venueId, CreateCampaignRequest request, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.CreateCampaignAsync(venueId, request, ct);
    }

    public async Task<IReadOnlyList<CampaignDto>> GetCampaignsAsync(Guid userId, Guid venueId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.GetCampaignsAsync(venueId, ct);
    }

    public async Task CancelCampaignAsync(Guid userId, Guid venueId, long campaignId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        if (!await _repository.CancelCampaignAsync(venueId, campaignId, ct))
        {
            throw new ForbiddenException("manage.forbidden", "Campaign not found or no longer pending.");
        }
    }

    public async Task<StatsSummaryDto> GetStatsAsync(Guid userId, Guid venueId, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.GetStatsAsync(venueId, from, to, ct);
    }

    public async Task ReplyToReviewAsync(Guid userId, Guid reviewId, string text, CancellationToken ct = default)
        => await _reviewService.ReplyToReviewAsync(reviewId, userId, text, ct);

    public async Task<IReadOnlyList<ManageReviewDto>> GetVenueReviewsAsync(Guid userId, Guid venueId, string? status, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.GetVenueReviewsAsync(venueId, status, ct);
    }

    public async Task<IReadOnlyList<ManageBookingDto>> GetVenueBookingsAsync(Guid userId, Guid venueId, string? status, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.GetVenueBookingsAsync(venueId, status, ct);
    }

    public async Task UpdateBookingStatusAsync(Guid userId, Guid venueId, Guid bookingId, string newStatus, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        var currentStatus = await _repository.GetBookingStatusAsync(venueId, bookingId, ct)
            ?? throw new ForbiddenException("manage.forbidden", "Booking not found for this venue.");

        if (!BookingStatusMachine.CanTransition(currentStatus, newStatus))
        {
            throw new BookingException(BookingErrorCode.InvalidTransition, $"Cannot transition booking from '{currentStatus}' to '{newStatus}'.");
        }

        await _repository.UpdateBookingStatusAsync(venueId, bookingId, newStatus, ct);
    }

    public async Task<IReadOnlyList<AvailabilityBlockDto>> GetAvailabilityBlocksAsync(Guid userId, Guid venueId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.GetAvailabilityBlocksAsync(venueId, ct);
    }

    public async Task<long> CreateAvailabilityBlockAsync(Guid userId, Guid venueId, CreateAvailabilityBlockRequest request, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.CreateAvailabilityBlockAsync(venueId, request, ct);
    }

    public async Task DeleteAvailabilityBlockAsync(Guid userId, Guid venueId, long blockId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        if (!await _repository.DeleteAvailabilityBlockAsync(venueId, blockId, ct))
        {
            throw new ForbiddenException("manage.forbidden", "Availability block not found for this venue.");
        }
    }

    public async Task<IReadOnlyList<ManageBanquetRequestDto>> GetVenueBanquetRequestsAsync(Guid userId, Guid venueId, string? status, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.GetVenueBanquetRequestsAsync(venueId, status, ct);
    }

    public async Task UpdateBanquetRequestStatusAsync(Guid userId, Guid venueId, Guid requestId, string newStatus, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        var currentStatus = await _repository.GetBanquetRequestStatusAsync(venueId, requestId, ct)
            ?? throw new ForbiddenException("manage.forbidden", "Banquet request not found for this venue.");

        var allowed = currentStatus == "pending" && newStatus is "confirmed" or "rejected"
            || currentStatus is "pending" or "confirmed" && newStatus == "cancelled";
        if (!allowed)
        {
            throw new BanquetException(BanquetErrorCode.InvalidTransition, $"Cannot transition banquet request from '{currentStatus}' to '{newStatus}'.");
        }

        await _repository.UpdateBanquetRequestStatusAsync(venueId, requestId, newStatus, ct);
    }

    public async Task<IReadOnlyList<ManagePromotionDto>> GetPromotionsAsync(Guid userId, Guid venueId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.GetPromotionsAsync(venueId, ct);
    }

    public async Task<ManagePromotionDto> CreatePromotionAsync(Guid userId, Guid venueId, UpsertPromotionRequest request, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        return await _repository.CreatePromotionAsync(venueId, request, ct);
    }

    public async Task UpdatePromotionAsync(Guid userId, Guid venueId, long promotionId, UpsertPromotionRequest request, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        if (!await _repository.UpdatePromotionAsync(venueId, promotionId, request, ct))
        {
            throw new ForbiddenException("manage.forbidden", "Promotion not found for this venue.");
        }
    }

    public async Task DeletePromotionAsync(Guid userId, Guid venueId, long promotionId, CancellationToken ct = default)
    {
        await EnsureOwnsVenueAsync(userId, venueId, ct);
        if (!await _repository.DeletePromotionAsync(venueId, promotionId, ct))
        {
            throw new ForbiddenException("manage.forbidden", "Promotion not found for this venue.");
        }
    }
}
