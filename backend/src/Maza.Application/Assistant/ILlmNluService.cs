namespace Maza.Application.Assistant;

public record LlmFilters(
    string? Category,
    string[] Cuisines,
    string? Dish,
    int? MaxPrice,
    double? RadiusMeters,
    bool? Halal,
    bool? OpenNow,
    string? Purpose,
    string[] Features,
    string? Explanation
);

public interface ILlmNluService
{
    Task<LlmFilters?> ParseQueryAsync(string query, CancellationToken ct = default);
}
