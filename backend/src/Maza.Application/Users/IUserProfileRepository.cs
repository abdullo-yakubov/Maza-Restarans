using Maza.Domain.Identity;

namespace Maza.Application.Users;

public record UpdateProfileRequest(string? Nickname, string? AvatarUrl, string? Locale, string? Theme, long? DefaultCityId);
public record UpsertPreferencesRequest(long[] CuisineIds, short? SpicyLevel, int? BudgetMin, int? BudgetMax, string[] Allergies);
public record SubmitExpertVerificationRequest(string? Comment, string? DocumentsUrl);
public record ExpertVerificationStatusDto(long Id, string Status, string? Comment, DateTimeOffset CreatedAt, DateTimeOffset? ReviewedAt);

public interface IUserProfileRepository
{
    Task<User?> GetByIdAsync(Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetUserRoleCodesAsync(Guid userId, CancellationToken ct = default);
    Task UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct = default);
    Task<UserPreferences?> GetPreferencesAsync(Guid userId, CancellationToken ct = default);
    Task UpsertPreferencesAsync(Guid userId, UpsertPreferencesRequest request, CancellationToken ct = default);
    Task SoftDeleteUserAsync(Guid userId, CancellationToken ct = default);
    Task<ExpertVerificationStatusDto> SubmitExpertVerificationAsync(Guid userId, SubmitExpertVerificationRequest request, CancellationToken ct = default);
    Task<ExpertVerificationStatusDto?> GetMyLatestExpertVerificationAsync(Guid userId, CancellationToken ct = default);
}
