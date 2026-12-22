namespace Maza.Infrastructure.Options;

/// <summary>
/// Configuration for the Telegram Login Widget OAuth provider and the companion bot webhook.
/// No real bot is wired up yet — see <see cref="Auth.TelegramOAuthProvider"/> and
/// <c>TelegramWebhookController</c> for sandbox/live behavior.
/// </summary>
public class TelegramOptions
{
    public const string SectionName = "Telegram";

    /// <summary>Bot token issued by @BotFather, e.g. "123456:ABC-DEF...". Used both to verify
    /// Login Widget payloads (HMAC secret) and to call the Bot API (sendMessage) from the webhook.</summary>
    public string BotToken { get; set; } = string.Empty;

    /// <summary>Bot username without the leading '@', e.g. "maza_bot". Used by the frontend widget
    /// (data-telegram-login attribute) and for building deeplinks.</summary>
    public string BotUsername { get; set; } = string.Empty;

    /// <summary>Base URL of the web app used to build deeplinks sent back to users in bot replies,
    /// e.g. "https://maza.tj".</summary>
    public string WebAppBaseUrl { get; set; } = "https://maza.tj";

    /// <summary>
    /// When true (default), Login Widget signature verification is relaxed (logged, not hard-failed)
    /// when BotToken is empty/a placeholder, and the bot webhook never performs real HTTP calls to
    /// the Telegram Bot API — it only logs what it would have sent. Set to false only once a real
    /// BotToken/BotUsername are configured.
    /// </summary>
    public bool Sandbox { get; set; } = true;
}
