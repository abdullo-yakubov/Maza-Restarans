namespace Maza.Infrastructure.Options;

/// <summary>
/// Configuration for the local (Tajik) SMS provider used for OTP login and booking reminders.
/// No real provider is wired up yet — see <see cref="Sms.HttpSmsSender"/> for the sandbox/live behavior.
/// </summary>
public class SmsOptions
{
    public const string SectionName = "Sms";

    /// <summary>
    /// When true (default), no real HTTP call is made — messages are only logged, same behavior
    /// as the previous DevSmsSender. Set to false only once real BaseUrl/ApiKey/SenderName are configured.
    /// </summary>
    public bool Sandbox { get; set; } = true;

    /// <summary>Base URL of the SMS provider's REST API, e.g. "https://api.smsprovider.tj".</summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>API key/token issued by the provider.</summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>Sender name/ID shown to the recipient (some providers require pre-registration of this value).</summary>
    public string SenderName { get; set; } = "Maza";

    /// <summary>HTTP request timeout in seconds for the outbound send call.</summary>
    public int TimeoutSeconds { get; set; } = 10;
}
