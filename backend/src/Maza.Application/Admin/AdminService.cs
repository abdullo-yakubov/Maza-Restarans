using System.Text.Json;
using Maza.Application.Common;

namespace Maza.Application.Admin;

public class AdminService
{
    private readonly IAdminRepository _repository;

    public AdminService(IAdminRepository repository)
    {
        _repository = repository;
    }

    public Task<PagedResult<AdminUserDto>> GetUsersAsync(string? phone, string? role, string? status, int page, int pageSize, CancellationToken ct = default)
        => _repository.GetUsersAsync(phone, role, status, page, pageSize, ct);

    public async Task UpdateUserAsync(Guid actorId, Guid userId, UpdateUserRequest request, CancellationToken ct = default)
    {
        if (!await _repository.UpdateUserAsync(userId, request, ct))
        {
            throw new ForbiddenException("admin.not_found", "User not found.");
        }
        await _repository.WriteAuditLogAsync(actorId, "user.update", "user", userId.ToString(), JsonSerializer.Serialize(request), ct);
    }

    public async Task SetExpertAsync(Guid actorId, Guid userId, bool isExpert, CancellationToken ct = default)
    {
        if (!await _repository.SetExpertAsync(userId, isExpert, ct))
        {
            throw new ForbiddenException("admin.not_found", "User not found.");
        }
        await _repository.WriteAuditLogAsync(actorId, isExpert ? "user.make_expert" : "user.unmake_expert", "user", userId.ToString(), null, ct);
    }

    public Task<PagedResult<AdminVenueDto>> GetVenuesAsync(string? status, bool? verified, int page, int pageSize, CancellationToken ct = default)
        => _repository.GetVenuesAsync(status, verified, page, pageSize, ct);

    public async Task SetVenueVerifiedAsync(Guid actorId, Guid venueId, bool verified, CancellationToken ct = default)
    {
        if (!await _repository.SetVenueVerifiedAsync(venueId, verified, ct))
        {
            throw new ForbiddenException("admin.not_found", "Venue not found.");
        }
        await _repository.WriteAuditLogAsync(actorId, verified ? "venue.verify" : "venue.unverify", "venue", venueId.ToString(), null, ct);
    }

    /// <summary>Content-manager confirms an in-person "secret guest" visit — see ТЗ section 3.3 «Проверено нами» («тайный гость»).</summary>
    public async Task SetSecretGuestVerifiedAsync(Guid actorId, Guid venueId, string? notes, CancellationToken ct = default)
    {
        if (!await _repository.SetSecretGuestVerifiedAsync(venueId, notes, ct))
        {
            throw new ForbiddenException("admin.not_found", "Venue not found.");
        }
        await _repository.WriteAuditLogAsync(actorId, "venue.secret_guest_verify", "venue", venueId.ToString(), notes, ct);
    }

    public async Task AssignManagerAsync(Guid actorId, Guid venueId, Guid userId, CancellationToken ct = default)
    {
        if (!await _repository.AssignManagerAsync(venueId, userId, ct))
        {
            throw new ForbiddenException("admin.not_found", "Venue or user not found.");
        }
        await _repository.WriteAuditLogAsync(actorId, "venue.assign_manager", "venue", venueId.ToString(), JsonSerializer.Serialize(new { userId }), ct);
    }

    public async Task UpdateVenueAsync(Guid actorId, Guid venueId, UpdateVenueRequest request, CancellationToken ct = default)
    {
        if (!await _repository.UpdateVenueAsync(venueId, request, ct))
        {
            throw new ForbiddenException("admin.not_found", "Venue not found.");
        }
        await _repository.WriteAuditLogAsync(actorId, "venue.update", "venue", venueId.ToString(), JsonSerializer.Serialize(request), ct);
    }

    public async Task DeleteVenueAsync(Guid actorId, Guid venueId, CancellationToken ct = default)
    {
        if (!await _repository.DeleteVenueAsync(venueId, ct))
        {
            throw new ForbiddenException("admin.not_found", "Venue not found.");
        }
        await _repository.WriteAuditLogAsync(actorId, "venue.delete", "venue", venueId.ToString(), null, ct);
    }

    public Task<PagedResult<AdminReviewDto>> GetReviewsAsync(string? status, Guid? venueId, int page, int pageSize, CancellationToken ct = default)
        => _repository.GetReviewsAsync(status, venueId, page, pageSize, ct);

    public async Task DeleteReviewAsync(Guid actorId, Guid reviewId, CancellationToken ct = default)
    {
        if (!await _repository.DeleteReviewAsync(reviewId, ct))
        {
            throw new ForbiddenException("admin.not_found", "Review not found.");
        }
        await _repository.WriteAuditLogAsync(actorId, "review.delete", "review", reviewId.ToString(), null, ct);
    }

    public async Task UpdateReviewStatusAsync(Guid actorId, Guid reviewId, string status, CancellationToken ct = default)
    {
        if (!await _repository.UpdateReviewStatusAsync(reviewId, status, ct))
        {
            throw new ForbiddenException("admin.not_found", "Review not found.");
        }
        await _repository.WriteAuditLogAsync(actorId, $"review.{status}", "review", reviewId.ToString(), null, ct);
    }

    public Task<PagedResult<ModerationItemDto>> GetModerationQueueAsync(string? status, int page, int pageSize, CancellationToken ct = default)
        => _repository.GetModerationQueueAsync(status, page, pageSize, ct);

    public async Task DecideModerationAsync(Guid actorId, long id, ModerationDecisionRequest request, CancellationToken ct = default)
    {
        if (!await _repository.DecideModerationAsync(id, request, ct))
        {
            throw new ForbiddenException("admin.not_found", "Moderation item not found.");
        }
        await _repository.WriteAuditLogAsync(actorId, request.Approve ? "moderation.approve" : "moderation.reject", "moderation_queue", id.ToString(), JsonSerializer.Serialize(request), ct);
    }

    public Task<PagedResult<ReportDto>> GetReportsAsync(int page, int pageSize, CancellationToken ct = default)
        => _repository.GetReportsAsync(page, pageSize, ct);

    public Task<IReadOnlyList<DictionaryItemDto>> GetDictionaryAsync(DictionaryType type, CancellationToken ct = default)
        => _repository.GetDictionaryAsync(type, ct);

    public Task<DictionaryItemDto> CreateDictionaryItemAsync(DictionaryType type, UpsertDictionaryItemRequest request, CancellationToken ct = default)
        => _repository.CreateDictionaryItemAsync(type, request, ct);

    public async Task UpdateDictionaryItemAsync(DictionaryType type, long id, UpsertDictionaryItemRequest request, CancellationToken ct = default)
    {
        if (!await _repository.UpdateDictionaryItemAsync(type, id, request, ct))
        {
            throw new ForbiddenException("admin.not_found", "Dictionary item not found.");
        }
    }

    public async Task DeleteDictionaryItemAsync(DictionaryType type, long id, CancellationToken ct = default)
    {
        if (!await _repository.DeleteDictionaryItemAsync(type, id, ct))
        {
            throw new ForbiddenException("admin.not_found", "Dictionary item not found.");
        }
    }

    public Task<IReadOnlyList<CollectionDto>> GetCollectionsAsync(CancellationToken ct = default)
        => _repository.GetCollectionsAsync(ct);

    public Task<CollectionDto> CreateCollectionAsync(UpsertCollectionRequest request, CancellationToken ct = default)
        => _repository.CreateCollectionAsync(request, ct);

    public async Task UpdateCollectionAsync(long id, UpsertCollectionRequest request, CancellationToken ct = default)
    {
        if (!await _repository.UpdateCollectionAsync(id, request, ct))
        {
            throw new ForbiddenException("admin.not_found", "Collection not found.");
        }
    }

    public async Task DeleteCollectionAsync(long id, CancellationToken ct = default)
    {
        if (!await _repository.DeleteCollectionAsync(id, ct))
        {
            throw new ForbiddenException("admin.not_found", "Collection not found.");
        }
    }

    public Task AddCollectionItemAsync(long collectionId, Guid venueId, CancellationToken ct = default)
        => _repository.AddCollectionItemAsync(collectionId, venueId, ct);

    public Task RemoveCollectionItemAsync(long collectionId, Guid venueId, CancellationToken ct = default)
        => _repository.RemoveCollectionItemAsync(collectionId, venueId, ct);

    public Task<IReadOnlyList<BannerDto>> GetBannersAsync(CancellationToken ct = default)
        => _repository.GetBannersAsync(ct);

    public Task<BannerDto> CreateBannerAsync(UpsertBannerRequest request, CancellationToken ct = default)
        => _repository.CreateBannerAsync(request, ct);

    public async Task UpdateBannerAsync(long id, UpsertBannerRequest request, CancellationToken ct = default)
    {
        if (!await _repository.UpdateBannerAsync(id, request, ct))
        {
            throw new ForbiddenException("admin.not_found", "Banner not found.");
        }
    }

    public async Task DeleteBannerAsync(long id, CancellationToken ct = default)
    {
        if (!await _repository.DeleteBannerAsync(id, ct))
        {
            throw new ForbiddenException("admin.not_found", "Banner not found.");
        }
    }

    public Task<StatsOverviewDto> GetStatsOverviewAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
        => _repository.GetStatsOverviewAsync(from, to, ct);

    public Task<PagedResult<AdminSubscriptionDto>> GetSubscriptionsAsync(string? plan, string? status, int page, int pageSize, CancellationToken ct = default)
        => _repository.GetSubscriptionsAsync(plan, status, page, pageSize, ct);

    public async Task UpdateSubscriptionAsync(Guid actorId, long id, UpdateSubscriptionRequest request, CancellationToken ct = default)
    {
        if (!await _repository.UpdateSubscriptionAsync(id, request, ct))
        {
            throw new ForbiddenException("admin.not_found", "Subscription not found.");
        }
        await _repository.WriteAuditLogAsync(actorId, "subscription.update", "subscription", id.ToString(), JsonSerializer.Serialize(request), ct);
    }

    public Task<PagedResult<AdminCampaignDto>> GetCampaignsAsync(string? status, int page, int pageSize, CancellationToken ct = default)
        => _repository.GetCampaignsAsync(status, page, pageSize, ct);

    public async Task UpdateCampaignStatusAsync(Guid actorId, long id, UpdateCampaignStatusRequest request, CancellationToken ct = default)
    {
        if (!await _repository.UpdateCampaignStatusAsync(id, request, ct))
        {
            throw new ForbiddenException("admin.not_found", "Campaign not found.");
        }
        await _repository.WriteAuditLogAsync(actorId, "campaign.update_status", "promotion_campaign", id.ToString(), JsonSerializer.Serialize(request), ct);
    }

    public Task<PagedResult<ExpertVerificationDto>> GetExpertVerificationsAsync(string? status, int page, int pageSize, CancellationToken ct = default)
        => _repository.GetExpertVerificationsAsync(status, page, pageSize, ct);

    public async Task DecideExpertVerificationAsync(Guid actorId, long id, DecideExpertVerificationRequest request, CancellationToken ct = default)
    {
        if (!await _repository.DecideExpertVerificationAsync(id, actorId, request, ct))
        {
            throw new ForbiddenException("admin.not_found", "Expert verification request not found.");
        }
        await _repository.WriteAuditLogAsync(actorId, request.Approve ? "expert_verification.approve" : "expert_verification.reject", "expert_verification_request", id.ToString(), JsonSerializer.Serialize(request), ct);
    }

    public Task<IReadOnlyList<TranslationDto>> GetTranslationsAsync(string? entityType, string? entityId, CancellationToken ct = default)
        => _repository.GetTranslationsAsync(entityType, entityId, ct);

    public Task<TranslationDto> UpsertTranslationAsync(UpsertTranslationRequest request, CancellationToken ct = default)
        => _repository.UpsertTranslationAsync(request, ct);

    public async Task DeleteTranslationAsync(long id, CancellationToken ct = default)
    {
        if (!await _repository.DeleteTranslationAsync(id, ct))
        {
            throw new ForbiddenException("admin.not_found", "Translation not found.");
        }
    }

    public Task<IReadOnlyList<FeatureFlagDto>> GetFeatureFlagsAsync(CancellationToken ct = default)
        => _repository.GetFeatureFlagsAsync(ct);

    public Task<FeatureFlagDto> UpsertFeatureFlagAsync(UpsertFeatureFlagRequest request, CancellationToken ct = default)
        => _repository.UpsertFeatureFlagAsync(request, ct);

    public async Task DeleteFeatureFlagAsync(long id, CancellationToken ct = default)
    {
        if (!await _repository.DeleteFeatureFlagAsync(id, ct))
        {
            throw new ForbiddenException("admin.not_found", "Feature flag not found.");
        }
    }

    public Task<PagedResult<AuditLogEntryDto>> GetAuditLogAsync(Guid? actorId, string? entityType, DateOnly? from, DateOnly? to, int page, int pageSize, CancellationToken ct = default)
        => _repository.GetAuditLogAsync(actorId, entityType, from, to, page, pageSize, ct);
}
