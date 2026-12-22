namespace Maza.Application.Manage;

public interface IManageRepository
{
    Task<bool> UserOwnsVenueAsync(Guid userId, Guid venueId, CancellationToken ct = default);
    Task<bool> UserIsOwnerAsync(Guid userId, Guid venueId, CancellationToken ct = default);
    Task<IReadOnlyList<ManageVenueListItemDto>> GetMyVenuesAsync(Guid userId, CancellationToken ct = default);
    Task<ManageVenueDetailDto?> GetVenueDetailAsync(Guid venueId, CancellationToken ct = default);
    Task UpdateVenueProfileAsync(Guid venueId, UpdateVenueProfileRequest request, CancellationToken ct = default);
    Task UpdateOccupancyAsync(Guid venueId, string status, CancellationToken ct = default);

    Task<IReadOnlyList<VenueStaffDto>> GetStaffAsync(Guid venueId, CancellationToken ct = default);
    Task<bool> AddStaffAsync(Guid venueId, Guid userId, string role, CancellationToken ct = default);
    Task RemoveStaffAsync(Guid venueId, long staffId, CancellationToken ct = default);

    Task UpsertMenuAsync(Guid venueId, MenuCategoryUpsert[] categories, CancellationToken ct = default);
    Task UpsertHoursAsync(Guid venueId, HoursUpsert[] hours, CancellationToken ct = default);

    Task<ManageMediaDto[]> AddMediaAsync(Guid venueId, string type, string url, CancellationToken ct = default);
    Task<ManageMediaDto[]> GetMediaAsync(Guid venueId, CancellationToken ct = default);
    Task DeleteMediaAsync(Guid venueId, long mediaId, CancellationToken ct = default);
    Task SetCoverMediaAsync(Guid venueId, long mediaId, CancellationToken ct = default);

    Task<IReadOnlyList<VacancyDto>> GetVacanciesAsync(Guid venueId, CancellationToken ct = default);
    Task<VacancyDto> CreateVacancyAsync(Guid venueId, UpsertVacancyRequest request, CancellationToken ct = default);
    Task<bool> UpdateVacancyAsync(Guid venueId, long vacancyId, UpsertVacancyRequest request, CancellationToken ct = default);
    Task<bool> DeleteVacancyAsync(Guid venueId, long vacancyId, CancellationToken ct = default);

    Task<SubscriptionDto> GetSubscriptionAsync(Guid venueId, CancellationToken ct = default);
    Task<CampaignDto> CreateCampaignAsync(Guid venueId, CreateCampaignRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<CampaignDto>> GetCampaignsAsync(Guid venueId, CancellationToken ct = default);
    Task<bool> CancelCampaignAsync(Guid venueId, long campaignId, CancellationToken ct = default);

    Task<StatsSummaryDto> GetStatsAsync(Guid venueId, DateOnly from, DateOnly to, CancellationToken ct = default);

    Task<IReadOnlyList<ManageReviewDto>> GetVenueReviewsAsync(Guid venueId, string? status, CancellationToken ct = default);

    Task<IReadOnlyList<ManageBookingDto>> GetVenueBookingsAsync(Guid venueId, string? status, CancellationToken ct = default);
    Task<string?> GetBookingStatusAsync(Guid venueId, Guid bookingId, CancellationToken ct = default);
    Task UpdateBookingStatusAsync(Guid venueId, Guid bookingId, string status, CancellationToken ct = default);

    Task<IReadOnlyList<AvailabilityBlockDto>> GetAvailabilityBlocksAsync(Guid venueId, CancellationToken ct = default);
    Task<long> CreateAvailabilityBlockAsync(Guid venueId, CreateAvailabilityBlockRequest request, CancellationToken ct = default);
    Task<bool> DeleteAvailabilityBlockAsync(Guid venueId, long blockId, CancellationToken ct = default);

    Task<IReadOnlyList<ManageBanquetRequestDto>> GetVenueBanquetRequestsAsync(Guid venueId, string? status, CancellationToken ct = default);
    Task<string?> GetBanquetRequestStatusAsync(Guid venueId, Guid requestId, CancellationToken ct = default);
    Task UpdateBanquetRequestStatusAsync(Guid venueId, Guid requestId, string status, CancellationToken ct = default);

    Task<IReadOnlyList<ManagePromotionDto>> GetPromotionsAsync(Guid venueId, CancellationToken ct = default);
    Task<ManagePromotionDto> CreatePromotionAsync(Guid venueId, UpsertPromotionRequest request, CancellationToken ct = default);
    Task<bool> UpdatePromotionAsync(Guid venueId, long promotionId, UpsertPromotionRequest request, CancellationToken ct = default);
    Task<bool> DeletePromotionAsync(Guid venueId, long promotionId, CancellationToken ct = default);
}
