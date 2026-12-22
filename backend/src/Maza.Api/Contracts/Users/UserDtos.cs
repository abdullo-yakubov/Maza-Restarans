namespace Maza.Api.Contracts.Users;

public record UpdateMeDto(string? Nickname, string? AvatarUrl, string? Locale, string? Theme, long? DefaultCityId);
public record PreferencesDto(long[] CuisineIds, short? SpicyLevel, int? BudgetMin, int? BudgetMax, string[] Allergies);

public record MeResponse(
    Guid Id, string Phone, string? Email, string Nickname, string? AvatarUrl,
    short Level, bool IsExpert, string Locale, string Theme, long? DefaultCityId, string Status);

public record SubmitExpertVerificationDto(string? Comment, string? DocumentsUrl);
