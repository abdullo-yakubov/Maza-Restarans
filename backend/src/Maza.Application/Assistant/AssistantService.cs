using Maza.Application.Venues;

namespace Maza.Application.Assistant;

public record SuggestRequest(string Query, double? Lat, double? Lng, int? Budget, string? Locale);

public record AssistantFiltersDto(
    string? Category,
    string[] Cuisines,
    string? Dish,
    int? MaxPrice,
    double? RadiusMeters,
    string? Purpose,
    string[] Features,
    bool? Halal,
    bool? OpenNow);

public record SuggestResponse(VenueListItemDto[] Suggestions, AssistantFiltersDto Filters, string Explanation);

public record SurpriseRequest(double? Lat, double? Lng);

public class AssistantService
{
    private const double DefaultRadiusMeters = 15000;

    private readonly VenuesQueryService _venuesQueryService;
    private readonly ILlmNluService _llmNluService;

    public AssistantService(VenuesQueryService venuesQueryService, ILlmNluService llmNluService)
    {
        _venuesQueryService = venuesQueryService;
        _llmNluService = llmNluService;
    }

    public async Task<SuggestResponse> SuggestAsync(SuggestRequest request, CancellationToken ct = default)
    {
        var sort = request.Lat is not null && request.Lng is not null ? VenueSort.Distance : VenueSort.Rating;

        LlmFilters? llmFilters = null;
        if (!string.IsNullOrWhiteSpace(request.Query))
        {
            try
            {
                llmFilters = await _llmNluService.ParseQueryAsync(request.Query, ct);
            }
            catch
            {
                // Fallback on error
            }
        }

        var radiusMeters = request.Lat is not null
            ? (llmFilters?.RadiusMeters ?? DefaultRadiusMeters)
            : (double?)null;

        var filter = new VenueListFilter(
            Q: llmFilters is null ? (string.IsNullOrWhiteSpace(request.Query) ? null : request.Query) : null,
            Category: llmFilters?.Category,
            Cuisines: llmFilters?.Cuisines ?? Array.Empty<string>(),
            PriceLevel: null,
            MinPrice: null,
            MaxPrice: request.Budget ?? llmFilters?.MaxPrice,
            RatingMin: null,
            Lat: request.Lat,
            Lng: request.Lng,
            RadiusMeters: radiusMeters,
            DistrictId: null,
            Purpose: llmFilters?.Purpose,
            Features: llmFilters?.Features ?? Array.Empty<string>(),
            Dish: llmFilters?.Dish,
            Halal: llmFilters?.Halal,
            HasAlcohol: null,
            OpenNow: llmFilters?.OpenNow,
            IsRamadanMenu: null,
            Sort: sort,
            Page: 1,
            PageSize: 3);

        var result = await _venuesQueryService.GetVenuesAsync(filter, ct);

        var filtersDto = new AssistantFiltersDto(
            Category: filter.Category,
            Cuisines: filter.Cuisines,
            Dish: filter.Dish,
            MaxPrice: filter.MaxPrice,
            RadiusMeters: filter.RadiusMeters,
            Purpose: filter.Purpose,
            Features: filter.Features,
            Halal: filter.Halal,
            OpenNow: filter.OpenNow);

        var explanation = !string.IsNullOrWhiteSpace(llmFilters?.Explanation)
            ? llmFilters!.Explanation!
            : BuildFallbackExplanation(result.Items.Count);

        return new SuggestResponse(result.Items.ToArray(), filtersDto, explanation);
    }

    private static string BuildFallbackExplanation(int count) => count > 0
        ? "Подобрали места, которые лучше всего соответствуют вашему запросу по кухне, цене и атмосфере."
        : "По вашему запросу ничего не нашлось — попробуйте сформулировать иначе или ослабить фильтры.";

    public async Task<VenueListItemDto?> SurpriseAsync(SurpriseRequest request, CancellationToken ct = default)
    {
        var filter = new VenueListFilter(
            Q: null, Category: null, Cuisines: Array.Empty<string>(), PriceLevel: null,
            MinPrice: null, MaxPrice: null, RatingMin: null,
            Lat: request.Lat, Lng: request.Lng, RadiusMeters: request.Lat is not null ? 15000 : null,
            DistrictId: null, Purpose: null, Features: Array.Empty<string>(), Dish: null,
            Halal: null, HasAlcohol: null, OpenNow: null, IsRamadanMenu: null,
            Sort: VenueSort.Popularity, Page: 1, PageSize: 20);

        var result = await _venuesQueryService.GetVenuesAsync(filter, ct);
        if (result.Items.Count == 0) return null;

        return result.Items[Random.Shared.Next(result.Items.Count)];
    }
}
