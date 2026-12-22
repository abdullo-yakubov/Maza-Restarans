using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Maza.Application.Assistant;
using Maza.Infrastructure.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Maza.Api.Controllers;

// Minimal DTOs for the subset of the Telegram Bot API "Update" object we actually need.
// Real Update payloads carry many more optional fields (edited_message, callback_query,
// inline_query, etc.) — everything is nullable/defensive here since we only react to
// `message.text` for "/start" and free-text assistant queries.
public record TelegramUpdate(TelegramMessage? Message);

public record TelegramMessage(
    [property: JsonPropertyName("message_id")] long? MessageId,
    TelegramFrom? From,
    TelegramChat? Chat,
    string? Text);

public record TelegramFrom(
    long Id,
    [property: JsonPropertyName("first_name")] string? FirstName,
    string? Username);

public record TelegramChat(long Id);

/// <summary>
/// Minimal webhook for the Maza Telegram bot. Handles "/start" with a welcome message + deeplink
/// button into the web app, and free text by delegating to the existing AssistantService (the
/// same NLU/venue-suggestion logic used by POST /api/v1/assistant/suggest) — no LLM calls are
/// reimplemented here.
///
/// Production setup (not done by this controller): register the webhook URL once via
/// `https://api.telegram.org/bot{token}/setWebhook?url={WebAppBaseUrl}/api/v1/telegram/webhook`.
/// </summary>
[ApiController]
[Route("api/v1/telegram")]
public class TelegramWebhookController : ControllerBase
{
    private readonly AssistantService _assistantService;
    private readonly TelegramOptions _options;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<TelegramWebhookController> _logger;

    public TelegramWebhookController(
        AssistantService assistantService,
        IOptions<TelegramOptions> options,
        IHttpClientFactory httpClientFactory,
        ILogger<TelegramWebhookController> logger)
    {
        _assistantService = assistantService;
        _options = options.Value;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook([FromBody] TelegramUpdate update, CancellationToken ct)
    {
        var chatId = update.Message?.Chat?.Id;
        var text = update.Message?.Text;

        if (chatId is null || string.IsNullOrWhiteSpace(text))
        {
            // Update we don't care about (e.g. edited_message, non-text message, missing chat) —
            // Telegram only cares that we return 200 OK promptly.
            return Ok();
        }

        if (text.Trim().StartsWith("/start", StringComparison.OrdinalIgnoreCase))
        {
            await HandleStartAsync(chatId.Value, ct);
            return Ok();
        }

        await HandleAssistantQueryAsync(chatId.Value, text, ct);
        return Ok();
    }

    private async Task HandleStartAsync(long chatId, CancellationToken ct)
    {
        const string welcome =
            "Привет! Я бот Maza — помогу найти заведение в Таджикистане 🍽️\n\n" +
            "Просто напиши, что ищешь, например: «хочу плов на семью бюджет 150 сомони» — " +
            "и я подберу варианты. Или открой приложение по кнопке ниже.";

        var keyboard = new
        {
            inline_keyboard = new[]
            {
                new[]
                {
                    new { text = "Открыть Maza", url = _options.WebAppBaseUrl },
                },
            },
        };

        await SendMessageAsync(chatId, welcome, keyboard, ct);
    }

    private async Task HandleAssistantQueryAsync(long chatId, string text, CancellationToken ct)
    {
        try
        {
            // Reuses the exact same AssistantService.SuggestAsync used by POST /api/v1/assistant/suggest.
            // No lat/lng available from a plain Telegram text message, so geo-based filtering/sorting
            // is skipped (SuggestRequest tolerates null Lat/Lng).
            var result = await _assistantService.SuggestAsync(new SuggestRequest(text, Lat: null, Lng: null, Budget: null, Locale: "ru"), ct);

            if (result.Suggestions.Length == 0)
            {
                await SendMessageAsync(chatId, result.Explanation, replyMarkup: null, ct);
                return;
            }

            var lines = new List<string> { result.Explanation, string.Empty };
            foreach (var venue in result.Suggestions)
            {
                var deeplink = $"{_options.WebAppBaseUrl.TrimEnd('/')}/venue/{venue.Id}";
                lines.Add($"• {venue.Name} — {deeplink}");
            }

            await SendMessageAsync(chatId, string.Join('\n', lines), replyMarkup: null, ct);
        }
        catch (Exception ex)
        {
            // The assistant pipeline calls an LLM internally and can fail for many reasons
            // (provider timeout, quota, etc.) — never let that surface as a webhook 500, which
            // Telegram would interpret as "retry this update", potentially looping.
            _logger.LogWarning(ex, "Telegram bot: assistant suggestion failed for chat {ChatId}", chatId);
            await SendMessageAsync(chatId, "Не получилось подобрать варианты, попробуй переформулировать запрос 🙏", replyMarkup: null, ct);
        }
    }

    private async Task SendMessageAsync(long chatId, string text, object? replyMarkup, CancellationToken ct)
    {
        var isPlaceholderToken = string.IsNullOrWhiteSpace(_options.BotToken);
        if (_options.Sandbox && isPlaceholderToken)
        {
            // Mirrors HttpSmsSender's sandbox behavior: no real bot token configured yet, so just
            // log what would have been sent instead of making a doomed HTTP call.
            _logger.LogInformation("[TelegramWebhook:Sandbox] sendMessage to chat {ChatId}: {Text}", chatId, text);
            return;
        }

        if (isPlaceholderToken)
        {
            _logger.LogError("[TelegramWebhook] Cannot send message — BotToken is not configured and Sandbox=false.");
            return;
        }

        var payload = new Dictionary<string, object?>
        {
            ["chat_id"] = chatId,
            ["text"] = text,
        };
        if (replyMarkup is not null)
        {
            payload["reply_markup"] = replyMarkup;
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            using var response = await client.PostAsJsonAsync(
                $"https://api.telegram.org/bot{_options.BotToken}/sendMessage", payload, ct);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("Telegram sendMessage to chat {ChatId} failed: {Status} {Body}", chatId, response.StatusCode, body);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Telegram sendMessage to chat {ChatId} threw", chatId);
        }
    }
}
