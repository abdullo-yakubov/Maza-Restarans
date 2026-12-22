using Maza.Application.Users;
using Maza.Domain.Identity;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Users;

public class UserProfileRepository : IUserProfileRepository
{
    private readonly MazaDbContext _db;

    public UserProfileRepository(MazaDbContext db)
    {
        _db = db;
    }

    public Task<User?> GetByIdAsync(Guid userId, CancellationToken ct = default)
        => _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);

    public async Task<IReadOnlyList<string>> GetUserRoleCodesAsync(Guid userId, CancellationToken ct = default)
        => await _db.UserRoles.Where(ur => ur.UserId == userId)
            .Join(_db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Code)
            .ToListAsync(ct);

    public async Task UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null)
        {
            return;
        }

        if (request.Nickname is not null) user.Nickname = request.Nickname;
        if (request.AvatarUrl is not null) user.AvatarUrl = request.AvatarUrl;
        if (request.Locale is not null) user.Locale = request.Locale;
        if (request.Theme is not null) user.Theme = request.Theme;
        if (request.DefaultCityId is not null) user.DefaultCityId = request.DefaultCityId;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        await _db.SaveChangesAsync(ct);
    }

    public Task<UserPreferences?> GetPreferencesAsync(Guid userId, CancellationToken ct = default)
        => _db.UserPreferences.FirstOrDefaultAsync(p => p.UserId == userId, ct);

    public async Task UpsertPreferencesAsync(Guid userId, UpsertPreferencesRequest request, CancellationToken ct = default)
    {
        var prefs = await _db.UserPreferences.FirstOrDefaultAsync(p => p.UserId == userId, ct);
        if (prefs is null)
        {
            prefs = new UserPreferences { UserId = userId };
            _db.UserPreferences.Add(prefs);
        }

        prefs.CuisineIds = request.CuisineIds;
        prefs.SpicyLevel = request.SpicyLevel;
        prefs.BudgetMin = request.BudgetMin;
        prefs.BudgetMax = request.BudgetMax;
        prefs.Allergies = request.Allergies;

        await _db.SaveChangesAsync(ct);
    }

    public async Task SoftDeleteUserAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is not null)
        {
            user.DeletedAt = DateTimeOffset.UtcNow;
            user.Status = "deleted";
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task<ExpertVerificationStatusDto> SubmitExpertVerificationAsync(Guid userId, SubmitExpertVerificationRequest request, CancellationToken ct = default)
    {
        var entity = new ExpertVerificationRequest
        {
            UserId = userId,
            Comment = request.Comment,
            DocumentsUrl = request.DocumentsUrl,
        };
        _db.ExpertVerificationRequests.Add(entity);
        await _db.SaveChangesAsync(ct);
        return new ExpertVerificationStatusDto(entity.Id, entity.Status, entity.Comment, entity.CreatedAt, entity.ReviewedAt);
    }

    public async Task<ExpertVerificationStatusDto?> GetMyLatestExpertVerificationAsync(Guid userId, CancellationToken ct = default)
        => await _db.ExpertVerificationRequests.AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ExpertVerificationStatusDto(r.Id, r.Status, r.Comment, r.CreatedAt, r.ReviewedAt))
            .FirstOrDefaultAsync(ct);
}
