using Maza.Application.Auth;
using Maza.Domain.Identity;

namespace Maza.Application.Users;

public class UserProfileException : Exception
{
    public string Code { get; }
    public UserProfileException(string code, string message) : base(message) => Code = code;
}

public class UserProfileService
{
    private readonly IUserProfileRepository _repository;
    private readonly IAuthRepository _authRepository;

    public UserProfileService(IUserProfileRepository repository, IAuthRepository authRepository)
    {
        _repository = repository;
        _authRepository = authRepository;
    }

    public async Task<User> GetProfileAsync(Guid userId, CancellationToken ct = default)
        => await _repository.GetByIdAsync(userId, ct)
            ?? throw new UserProfileException("user.not_found", "User not found.");

    public Task UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct = default)
        => _repository.UpdateProfileAsync(userId, request, ct);

    public Task<UserPreferences?> GetPreferencesAsync(Guid userId, CancellationToken ct = default)
        => _repository.GetPreferencesAsync(userId, ct);

    public Task UpsertPreferencesAsync(Guid userId, UpsertPreferencesRequest request, CancellationToken ct = default)
        => _repository.UpsertPreferencesAsync(userId, request, ct);

    public async Task DeleteAccountAsync(Guid userId, CancellationToken ct = default)
    {
        await _repository.SoftDeleteUserAsync(userId, ct);
        await _authRepository.RevokeAllRefreshTokensForUserAsync(userId, ct);
    }

    public Task<ExpertVerificationStatusDto> SubmitExpertVerificationAsync(Guid userId, SubmitExpertVerificationRequest request, CancellationToken ct = default)
        => _repository.SubmitExpertVerificationAsync(userId, request, ct);

    public Task<ExpertVerificationStatusDto?> GetMyLatestExpertVerificationAsync(Guid userId, CancellationToken ct = default)
        => _repository.GetMyLatestExpertVerificationAsync(userId, ct);
}
