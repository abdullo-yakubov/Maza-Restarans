namespace Maza.Application.Gamification;

public record BadgeDto(
    string Code, string NameRu, string NameTj, string NameEn, string Icon, DateTimeOffset AwardedAt,
    string? DescriptionRu, string? DescriptionTj, string? DescriptionEn);

public record GastroPassportItemDto(long DishId, string Code, string NameRu, string NameTj, string NameEn, DateTimeOffset UnlockedAt);

/// <summary>Every seeded dish, flagged with whether this user has unlocked it yet — drives the "collect them all" grid.</summary>
public record GastroPassportCatalogItemDto(
    long DishId, string Code, string NameRu, string NameTj, string NameEn, bool IsUnlocked, DateTimeOffset? UnlockedAt);

public record LevelProgressDto(short Level, int Xp, int XpIntoLevel, int XpForNextLevel);

public record PassportDto(
    IReadOnlyList<BadgeDto> Badges,
    IReadOnlyList<GastroPassportItemDto> Dishes,
    IReadOnlyList<GastroPassportCatalogItemDto> DishCatalog,
    LevelProgressDto Level);

public interface IGamificationRepository
{
    Task<PassportDto> GetPassportAsync(Guid userId, CancellationToken ct = default);
}
