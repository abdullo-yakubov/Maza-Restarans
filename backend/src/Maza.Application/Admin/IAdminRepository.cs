namespace Maza.Application.Admin;

public enum DictionaryType { Cuisines, Features, Dishes, Categories, Cities, Districts }

public interface IAdminRepository
{
    Task<PagedResult<AdminUserDto>> GetUsersAsync(string? phone, string? role, string? status, int page, int pageSize, CancellationToken ct = default);
    Task<bool> UpdateUserAsync(Guid userId, UpdateUserRequest request, CancellationToken ct = default);
    Task<bool> SetExpertAsync(Guid userId, bool isExpert, CancellationToken ct = default);

    Task<PagedResult<AdminVenueDto>> GetVenuesAsync(string? status, bool? verified, int page, int pageSize, CancellationToken ct = default);
    Task<bool> SetVenueVerifiedAsync(Guid venueId, bool verified, CancellationToken ct = default);
    Task<bool> SetSecretGuestVerifiedAsync(Guid venueId, string? notes, CancellationToken ct = default);
    Task<bool> AssignManagerAsync(Guid venueId, Guid userId, CancellationToken ct = default);
    Task<bool> UpdateVenueAsync(Guid venueId, UpdateVenueRequest request, CancellationToken ct = default);
    Task<bool> DeleteVenueAsync(Guid venueId, CancellationToken ct = default);

    Task<PagedResult<AdminReviewDto>> GetReviewsAsync(string? status, Guid? venueId, int page, int pageSize, CancellationToken ct = default);
    Task<bool> DeleteReviewAsync(Guid reviewId, CancellationToken ct = default);
    Task<bool> UpdateReviewStatusAsync(Guid reviewId, string status, CancellationToken ct = default);

    Task<PagedResult<ModerationItemDto>> GetModerationQueueAsync(string? status, int page, int pageSize, CancellationToken ct = default);
    Task<bool> DecideModerationAsync(long id, ModerationDecisionRequest request, CancellationToken ct = default);
    Task<PagedResult<ReportDto>> GetReportsAsync(int page, int pageSize, CancellationToken ct = default);

    Task<IReadOnlyList<DictionaryItemDto>> GetDictionaryAsync(DictionaryType type, CancellationToken ct = default);
    Task<DictionaryItemDto> CreateDictionaryItemAsync(DictionaryType type, UpsertDictionaryItemRequest request, CancellationToken ct = default);
    Task<bool> UpdateDictionaryItemAsync(DictionaryType type, long id, UpsertDictionaryItemRequest request, CancellationToken ct = default);
    Task<bool> DeleteDictionaryItemAsync(DictionaryType type, long id, CancellationToken ct = default);

    Task<IReadOnlyList<CollectionDto>> GetCollectionsAsync(CancellationToken ct = default);
    Task<CollectionDto> CreateCollectionAsync(UpsertCollectionRequest request, CancellationToken ct = default);
    Task<bool> UpdateCollectionAsync(long id, UpsertCollectionRequest request, CancellationToken ct = default);
    Task<bool> DeleteCollectionAsync(long id, CancellationToken ct = default);
    Task<bool> AddCollectionItemAsync(long collectionId, Guid venueId, CancellationToken ct = default);
    Task<bool> RemoveCollectionItemAsync(long collectionId, Guid venueId, CancellationToken ct = default);

    Task<IReadOnlyList<BannerDto>> GetBannersAsync(CancellationToken ct = default);
    Task<BannerDto> CreateBannerAsync(UpsertBannerRequest request, CancellationToken ct = default);
    Task<bool> UpdateBannerAsync(long id, UpsertBannerRequest request, CancellationToken ct = default);
    Task<bool> DeleteBannerAsync(long id, CancellationToken ct = default);

    Task<StatsOverviewDto> GetStatsOverviewAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
    Task WriteAuditLogAsync(Guid actorId, string action, string entityType, string entityId, string? diff, CancellationToken ct = default);

    Task<PagedResult<AdminSubscriptionDto>> GetSubscriptionsAsync(string? plan, string? status, int page, int pageSize, CancellationToken ct = default);
    Task<bool> UpdateSubscriptionAsync(long id, UpdateSubscriptionRequest request, CancellationToken ct = default);

    Task<PagedResult<AdminCampaignDto>> GetCampaignsAsync(string? status, int page, int pageSize, CancellationToken ct = default);
    Task<bool> UpdateCampaignStatusAsync(long id, UpdateCampaignStatusRequest request, CancellationToken ct = default);

    Task<PagedResult<ExpertVerificationDto>> GetExpertVerificationsAsync(string? status, int page, int pageSize, CancellationToken ct = default);
    Task<bool> DecideExpertVerificationAsync(long id, Guid reviewerId, DecideExpertVerificationRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<TranslationDto>> GetTranslationsAsync(string? entityType, string? entityId, CancellationToken ct = default);
    Task<TranslationDto> UpsertTranslationAsync(UpsertTranslationRequest request, CancellationToken ct = default);
    Task<bool> DeleteTranslationAsync(long id, CancellationToken ct = default);

    Task<IReadOnlyList<FeatureFlagDto>> GetFeatureFlagsAsync(CancellationToken ct = default);
    Task<FeatureFlagDto> UpsertFeatureFlagAsync(UpsertFeatureFlagRequest request, CancellationToken ct = default);
    Task<bool> DeleteFeatureFlagAsync(long id, CancellationToken ct = default);

    Task<PagedResult<AuditLogEntryDto>> GetAuditLogAsync(Guid? actorId, string? entityType, DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct = default);
}
