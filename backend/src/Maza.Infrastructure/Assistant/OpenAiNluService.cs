using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Maza.Application.Assistant;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Maza.Infrastructure.Assistant;

public class OpenAiNluService : ILlmNluService
{
    private const string SystemPrompt = """
        You are the Maza AI assistant. Parse the user's natural-language search query for restaurants,
        cafes, teahouses and banquet halls in Tajikistan into structured search filters, and explain
        in one short friendly sentence (in the same language as the query) why these filters fit the request.

        Respond with ONLY a JSON object matching exactly this schema, no markdown, no extra text:
        {
          "category": string or null (one of: restaurant, teahouse, banquet_hall, recreation, cafe, bakery, fastfood),
          "cuisines": string[] (any of: tajik, uzbek, european, asian, fastfood, cafe),
          "dish": string or null (a specific dish mentioned, e.g. "plov", "osh", "shashlik"),
          "maxPrice": int or null (budget limit in somoni per person),
          "radiusMeters": number or null (search radius in meters, e.g. "near me" => 3000),
          "halal": bool or null,
          "openNow": bool or null,
          "purpose": string or null (one of: date, family, kids, business, group, birthday, wedding, funeral),
          "features": string[] (any of: parking, wifi, hookah, live_music, namozxona, kids_zone, tapchan, river, pool, cabins),
          "explanation": string (one short sentence explaining why these filters match the request)
        }
        """;

    private readonly HttpClient _httpClient;
    private readonly string? _apiKey;
    private readonly string _model;
    private readonly ILogger<OpenAiNluService> _logger;

    public OpenAiNluService(HttpClient httpClient, IConfiguration configuration, ILogger<OpenAiNluService> logger)
    {
        _httpClient = httpClient;
        _apiKey = configuration["OpenAi:ApiKey"];
        _model = configuration["OpenAi:Model"] ?? "gpt-4o-mini";
        _logger = logger;
    }

    public async Task<LlmFilters?> ParseQueryAsync(string query, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query)) return null;

        if (string.IsNullOrEmpty(_apiKey))
        {
            _logger.LogInformation("OpenAI API key not configured. Using local rule-based fallback NLU.");
            return ParseLocalRules(query);
        }

        try
        {
            var requestBody = new OpenAiChatRequest
            {
                Model = _model,
                ResponseFormat = new OpenAiResponseFormat { Type = "json_object" },
                Messages = new[]
                {
                    new OpenAiMessage { Role = "system", Content = SystemPrompt },
                    new OpenAiMessage { Role = "user", Content = query },
                }
            };

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions")
            {
                Content = JsonContent.Create(requestBody)
            };
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

            var response = await _httpClient.SendAsync(httpRequest, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("OpenAI API returned error: {StatusCode}. Falling back.", response.StatusCode);
                return ParseLocalRules(query);
            }

            var completion = await response.Content.ReadFromJsonAsync<OpenAiChatResponse>(cancellationToken: ct);
            var text = completion?.Choices?.FirstOrDefault()?.Message?.Content;

            if (string.IsNullOrWhiteSpace(text)) return ParseLocalRules(query);

            var parsed = JsonSerializer.Deserialize<OpenAiFiltersPayload>(text, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return parsed is null ? ParseLocalRules(query) : parsed.ToLlmFilters();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling OpenAI API. Falling back.");
            return ParseLocalRules(query);
        }
    }

    private LlmFilters ParseLocalRules(string query)
    {
        var normalized = query.ToLowerInvariant();

        string? category = null;
        if (normalized.Contains("ресторан") || normalized.Contains("restaurant")) category = "restaurant";
        else if (normalized.Contains("чайхон") || normalized.Contains("чойхон") || normalized.Contains("teahouse")) category = "teahouse";
        else if (normalized.Contains("тойхон") || normalized.Contains("банкет")) category = "banquet_hall";
        else if (normalized.Contains("зона отдыха") || normalized.Contains("истироҳат")) category = "recreation";
        else if (normalized.Contains("кофейн") || normalized.Contains("кафе") || normalized.Contains("cafe")) category = "cafe";
        else if (normalized.Contains("кондитер") || normalized.Contains("булоч")) category = "bakery";
        else if (normalized.Contains("фастфуд") || normalized.Contains("бургер") || normalized.Contains("fast food")) category = "fastfood";

        var cuisines = new List<string>();
        if (normalized.Contains("таджик") || normalized.Contains("национ") || normalized.Contains("ош")) cuisines.Add("tajik");
        if (normalized.Contains("узбек") || normalized.Contains("плов") || normalized.Contains("plov")) cuisines.Add("uzbek");
        if (normalized.Contains("европ")) cuisines.Add("european");
        if (normalized.Contains("азиат") || normalized.Contains("суши") || normalized.Contains("китай")) cuisines.Add("asian");

        string? dish = null;
        if (normalized.Contains("плов") || normalized.Contains("plov")) dish = "plov";
        else if (normalized.Contains("шашлык") || normalized.Contains("shashlik")) dish = "shashlik";
        else if (normalized.Contains("манты") || normalized.Contains("manty")) dish = "manty";
        else if (normalized.Contains("суши") || normalized.Contains("sushi")) dish = "sushi";

        double? radiusMeters = null;
        if (normalized.Contains("рядом") || normalized.Contains("около меня") || normalized.Contains("near me") || normalized.Contains("near")) radiusMeters = 3000;

        bool? halal = null;
        if (normalized.Contains("халол") || normalized.Contains("halal")) halal = true;

        bool? openNow = null;
        if (normalized.Contains("открыто сейчас") || normalized.Contains("работает сейчас") || normalized.Contains("open now")) openNow = true;

        string? purpose = null;
        if (normalized.Contains("свидан") || normalized.Contains("девушк") || normalized.Contains("romantic")) purpose = "date";
        else if (normalized.Contains("семейн") || normalized.Contains("семь") || normalized.Contains("family")) purpose = "family";
        else if (normalized.Contains("детей") || normalized.Contains("детск") || normalized.Contains("kids")) purpose = "kids";
        else if (normalized.Contains("бизнес") || normalized.Contains("делов") || normalized.Contains("business")) purpose = "business";

        var features = new List<string>();
        if (normalized.Contains("парковк") || normalized.Contains("стоян") || normalized.Contains("parking")) features.Add("parking");
        if (normalized.Contains("wi-fi") || normalized.Contains("вайфай") || normalized.Contains("wifi")) features.Add("wifi");
        if (normalized.Contains("кальян") || normalized.Contains("hookah")) features.Add("hookah");
        if (normalized.Contains("музык") || normalized.Contains("live music")) features.Add("live_music");
        if (normalized.Contains("намозхон") || normalized.Contains("мечеть")) features.Add("namozxona");
        if (normalized.Contains("детская площадка") || normalized.Contains("детская зона")) features.Add("kids_zone");
        if (normalized.Contains("тапчан") || normalized.Contains("сурфа")) features.Add("tapchan");
        if (normalized.Contains("реки") || normalized.Contains("у воды") || normalized.Contains("river")) features.Add("river");
        if (normalized.Contains("бассейн") || normalized.Contains("pool")) features.Add("pool");
        if (normalized.Contains("домик") || normalized.Contains("коттедж") || normalized.Contains("cabin")) features.Add("cabins");

        var explanation = purpose is not null || dish is not null || cuisines.Count > 0 || halal == true
            ? "Подобрали места по ключевым словам вашего запроса: кухня, блюдо и атмосфера."
            : "Показываем популярные места рядом с вами по вашему запросу.";

        return new LlmFilters(
            Category: category,
            Cuisines: cuisines.ToArray(),
            Dish: dish,
            MaxPrice: null,
            RadiusMeters: radiusMeters,
            Halal: halal,
            OpenNow: openNow,
            Purpose: purpose,
            Features: features.ToArray(),
            Explanation: explanation
        );
    }
}

internal class OpenAiChatRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("response_format")]
    public OpenAiResponseFormat ResponseFormat { get; set; } = new();

    [JsonPropertyName("messages")]
    public OpenAiMessage[] Messages { get; set; } = Array.Empty<OpenAiMessage>();

    [JsonPropertyName("temperature")]
    public double Temperature { get; set; } = 0.2;
}

internal class OpenAiResponseFormat
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "json_object";
}

internal class OpenAiMessage
{
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;

    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}

internal class OpenAiChatResponse
{
    [JsonPropertyName("choices")]
    public OpenAiChoice[]? Choices { get; set; }
}

internal class OpenAiChoice
{
    [JsonPropertyName("message")]
    public OpenAiMessage? Message { get; set; }
}

internal class OpenAiFiltersPayload
{
    [JsonPropertyName("category")]
    public string? Category { get; set; }

    [JsonPropertyName("cuisines")]
    public string[]? Cuisines { get; set; }

    [JsonPropertyName("dish")]
    public string? Dish { get; set; }

    [JsonPropertyName("maxPrice")]
    public int? MaxPrice { get; set; }

    [JsonPropertyName("radiusMeters")]
    public double? RadiusMeters { get; set; }

    [JsonPropertyName("halal")]
    public bool? Halal { get; set; }

    [JsonPropertyName("openNow")]
    public bool? OpenNow { get; set; }

    [JsonPropertyName("purpose")]
    public string? Purpose { get; set; }

    [JsonPropertyName("features")]
    public string[]? Features { get; set; }

    [JsonPropertyName("explanation")]
    public string? Explanation { get; set; }

    public LlmFilters ToLlmFilters() => new(
        Category: Category,
        Cuisines: Cuisines ?? Array.Empty<string>(),
        Dish: Dish,
        MaxPrice: MaxPrice,
        RadiusMeters: RadiusMeters,
        Halal: Halal,
        OpenNow: OpenNow,
        Purpose: Purpose,
        Features: Features ?? Array.Empty<string>(),
        Explanation: Explanation);
}
