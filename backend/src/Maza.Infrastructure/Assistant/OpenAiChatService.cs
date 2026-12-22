using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Maza.Application.Assistant.Chat;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Maza.Infrastructure.Assistant;

public class OpenAiChatService : IAiChatService
{
    private const string SystemPrompt = """
        Ты ассистент системы Maza.
        Отвечай только по системе.
        Не придумывай данные.

        Контекст:
        - авторизация (OTP)
        - бронирования (pending)
        - отзывы (модерация)
        - роли (admin/moderator/user)
        """;

    private const string FallbackAnswer =
        "Не удалось получить ответ от AI-сервиса. Уточните, пожалуйста, ваш вопрос про авторизацию (OTP), " +
        "бронирования, отзывы или роли пользователей — я постараюсь помочь по доступной информации о системе Maza.";

    private readonly HttpClient _httpClient;
    private readonly string? _apiKey;
    private readonly string _model;
    private readonly ILogger<OpenAiChatService> _logger;

    public OpenAiChatService(HttpClient httpClient, IConfiguration configuration, ILogger<OpenAiChatService> logger)
    {
        _httpClient = httpClient;
        _apiKey = configuration["OpenAi:ApiKey"];
        _model = configuration["OpenAi:Model"] ?? "gpt-4o-mini";
        _logger = logger;
    }

    public async Task<AiChatAnswer> AnswerAsync(AiChatRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_apiKey))
        {
            _logger.LogInformation("OpenAI API key not configured. Using rule-based chat fallback.");
            return new AiChatAnswer(BuildLocalAnswer(request.Message), UsedLlm: false);
        }

        try
        {
            var messages = new List<OpenAiMessage> { new() { Role = "system", Content = SystemPrompt } };
            foreach (var turn in request.History)
            {
                messages.Add(new OpenAiMessage { Role = turn.Role, Content = turn.Content });
            }
            messages.Add(new OpenAiMessage { Role = "user", Content = request.Message });

            var requestBody = new OpenAiChatCompletionRequest
            {
                Model = _model,
                Messages = messages.ToArray(),
            };

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions")
            {
                Content = JsonContent.Create(requestBody)
            };
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

            var response = await _httpClient.SendAsync(httpRequest, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("OpenAI chat API returned error: {StatusCode}. Falling back.", response.StatusCode);
                return new AiChatAnswer(BuildLocalAnswer(request.Message), UsedLlm: false);
            }

            var completion = await response.Content.ReadFromJsonAsync<OpenAiChatCompletionResponse>(cancellationToken: ct);
            var text = completion?.Choices?.FirstOrDefault()?.Message?.Content;

            return string.IsNullOrWhiteSpace(text)
                ? new AiChatAnswer(BuildLocalAnswer(request.Message), UsedLlm: false)
                : new AiChatAnswer(text, UsedLlm: true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling OpenAI chat API. Falling back.");
            return new AiChatAnswer(BuildLocalAnswer(request.Message), UsedLlm: false);
        }
    }

    private static string BuildLocalAnswer(string message)
    {
        var normalized = message.ToLowerInvariant();

        if (normalized.Contains("otp") || normalized.Contains("код") || normalized.Contains("авторизац") || normalized.Contains("войти"))
        {
            return "Авторизация в Maza происходит по одноразовому коду (OTP), который присылается на телефон. " +
                   "Введите номер телефона, получите код и подтвердите его в форме входа.";
        }

        if (normalized.Contains("бронир") || normalized.Contains("booking") || normalized.Contains("pending"))
        {
            return "Бронирование создаётся со статусом pending и ожидает подтверждения заведением. " +
                   "Статус брони можно отследить в разделе «Мои бронирования».";
        }

        if (normalized.Contains("отзыв") || normalized.Contains("review") || normalized.Contains("модера"))
        {
            return "Отзывы проходят модерацию перед публикацией, чтобы исключить недостоверный или оскорбительный контент.";
        }

        if (normalized.Contains("роль") || normalized.Contains("admin") || normalized.Contains("moderator") || normalized.Contains("role"))
        {
            return "В системе Maza есть роли: admin (полный доступ), moderator (модерация отзывов и контента) и user (обычный пользователь).";
        }

        return FallbackAnswer;
    }
}

internal class OpenAiChatCompletionRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("messages")]
    public OpenAiMessage[] Messages { get; set; } = Array.Empty<OpenAiMessage>();

    [JsonPropertyName("temperature")]
    public double Temperature { get; set; } = 0.3;
}

internal class OpenAiChatCompletionResponse
{
    [JsonPropertyName("choices")]
    public OpenAiChatChoice[]? Choices { get; set; }
}

internal class OpenAiChatChoice
{
    [JsonPropertyName("message")]
    public OpenAiMessage? Message { get; set; }
}
