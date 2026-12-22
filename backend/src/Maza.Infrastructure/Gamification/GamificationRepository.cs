using Maza.Application.Gamification;
using Maza.Domain.Gamification;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maza.Infrastructure.Gamification;

public class GamificationRepository : IGamificationRepository
{
    private readonly MazaDbContext _db;

    public GamificationRepository(MazaDbContext db)
    {
        _db = db;
    }

    private const int XpPerLevel = 100;

    public async Task<PassportDto> GetPassportAsync(Guid userId, CancellationToken ct = default)
    {
        var reviewsCount = await _db.Reviews.CountAsync(r => r.UserId == userId && r.Status == "published", ct);
        var distinctVenuesVisited = await _db.Visits.Where(v => v.UserId == userId && v.Verified)
            .Select(v => v.VenueId).Distinct().CountAsync(ct);
        var distinctDishesRated = await _db.GastroPassportEntries.CountAsync(g => g.UserId == userId, ct);

        await AwardEligibleBadgesAsync(userId, reviewsCount, distinctVenuesVisited, distinctDishesRated, ct);
        var badgesCount = await _db.UserBadges.CountAsync(ub => ub.UserId == userId, ct);

        var level = await SyncLevelAsync(userId, reviewsCount, distinctVenuesVisited, distinctDishesRated, badgesCount, ct);

        var badges = await _db.UserBadges
            .Where(ub => ub.UserId == userId)
            .OrderBy(ub => ub.AwardedAt)
            .Select(ub => new BadgeDto(
                ub.Badge!.Code, ub.Badge!.NameRu, ub.Badge!.NameTj, ub.Badge!.NameEn, ub.Badge!.Icon, ub.AwardedAt,
                ub.Badge!.DescriptionRu, ub.Badge!.DescriptionTj, ub.Badge!.DescriptionEn))
            .ToListAsync(ct);

        var dishes = await _db.GastroPassportEntries
            .Where(g => g.UserId == userId)
            .OrderBy(g => g.UnlockedAt)
            .Select(g => new GastroPassportItemDto(g.DishId, g.Dish!.Code, g.Dish!.NameRu, g.Dish!.NameTj, g.Dish!.NameEn, g.UnlockedAt))
            .ToListAsync(ct);

        var unlockedByDishId = dishes.ToDictionary(d => d.DishId, d => d.UnlockedAt);
        var dishCatalog = await _db.Dishes
            .OrderBy(d => d.Id)
            .Select(d => new { d.Id, d.Code, d.NameRu, d.NameTj, d.NameEn })
            .ToListAsync(ct);
        var catalog = dishCatalog
            .Select(d => new GastroPassportCatalogItemDto(
                d.Id, d.Code, d.NameRu, d.NameTj, d.NameEn,
                unlockedByDishId.ContainsKey(d.Id),
                unlockedByDishId.TryGetValue(d.Id, out var unlockedAt) ? unlockedAt : null))
            .ToList();

        return new PassportDto(badges, dishes, catalog, level);
    }

    private async Task AwardEligibleBadgesAsync(
        Guid userId, int reviewsCount, int distinctVenuesVisited, int distinctDishesRated, CancellationToken ct)
    {
        var eligibleCodes = new List<string>();
        if (reviewsCount >= 1) eligibleCodes.Add("first_review");
        if (reviewsCount >= 10) eligibleCodes.Add("gourmand");
        if (distinctVenuesVisited >= 5) eligibleCodes.Add("explorer");
        if (distinctDishesRated >= 5) eligibleCodes.Add("dish_collector");

        if (eligibleCodes.Count == 0)
        {
            return;
        }

        var alreadyAwarded = await _db.UserBadges.Where(ub => ub.UserId == userId)
            .Select(ub => ub.BadgeId).ToListAsync(ct);

        var badgesToAward = await _db.Badges
            .Where(b => eligibleCodes.Contains(b.Code) && !alreadyAwarded.Contains(b.Id))
            .ToListAsync(ct);

        if (badgesToAward.Count == 0)
        {
            return;
        }

        foreach (var badge in badgesToAward)
        {
            _db.UserBadges.Add(new UserBadge { UserId = userId, BadgeId = badge.Id });
        }

        await _db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// XP is derived from activity (reviews, verified visits, rated dishes, badges) rather than stored directly,
    /// so it's always consistent with what the user actually did. The User.Level column is kept in sync here
    /// for the few call sites (auth response, admin list) that only need a cheap level lookup without the full passport.
    /// </summary>
    private async Task<LevelProgressDto> SyncLevelAsync(
        Guid userId, int reviewsCount, int distinctVenuesVisited, int distinctDishesRated, int badgesCount, CancellationToken ct)
    {
        var xp = reviewsCount * 20 + distinctVenuesVisited * 15 + distinctDishesRated * 10 + badgesCount * 50;
        var level = (short)(1 + xp / XpPerLevel);
        var xpIntoLevel = xp % XpPerLevel;

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is not null && user.Level != level)
        {
            user.Level = level;
            await _db.SaveChangesAsync(ct);
        }

        return new LevelProgressDto(level, xp, xpIntoLevel, XpPerLevel);
    }
}
