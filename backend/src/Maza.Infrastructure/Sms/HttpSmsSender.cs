using System.Net.Http.Json;
using Maza.Application.Auth;
using Maza.Infrastructure.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Maza.Infrastructure.Sms;

/// <summary>
/// Real(-ish) SMS sender for the local Tajik SMS provider used for OTP login and booking reminders.
///
/// We do not have credentials for an actual provider yet, so this class operates in two modes
/// controlled by <see cref="SmsOptions.Sandbox"/>:
///
///   - Sandbox = true (default): behaves exactly like the previous DevSmsSender — logs the message
///     and returns, no network call. Safe for local/dev/CI without any real credentials.
///
///   - Sandbox = false: performs a real HTTP POST via IHttpClientFactory. The request shape below
///     (POST {BaseUrl}/send with JSON { apiKey, sender, phone, text }) is a GENERIC placeholder —
///     most Tajik SMS gateways (e.g. similar to Babilon/Megafon/Tcell aggregator APIs) use a comparable
///     REST shape, but the exact field names, auth scheme (header vs body token), and endpoint path
///     DEPEND ON THE ACTUAL PROVIDER CHOSEN and MUST be adjusted before going live.
/// </summary>
public class HttpSmsSender : ISmsSender
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IOptions<SmsOptions> _options;
    private readonly IHostEnvironment _env;
    private readonly ILogger<HttpSmsSender> _logger;

    public const string HttpClientName = "SmsProvider";

    public HttpSmsSender(
        IHttpClientFactory httpClientFactory,
        IOptions<SmsOptions> options,
        IHostEnvironment env,
        ILogger<HttpSmsSender> logger)
    {
        _httpClientFactory = httpClientFactory;
        _options = options;
        _env = env;
        _logger = logger;
    }

    public async Task SendAsync(string phone, string message, CancellationToken ct = default)
    {
        var options = _options.Value;

        if (options.Sandbox)
        {
            // Mirrors the previous DevSmsSender behavior: no real network call, just a dev-visible log line.
            if (_env.IsDevelopment())
            {
                _logger.LogInformation("[HttpSmsSender:Sandbox] SMS to {Phone}: {Message}", phone, message);
            }
            else
            {
                _logger.LogInformation("[HttpSmsSender:Sandbox] SMS dispatched to {Phone}", phone);
            }
            return;
        }

        // Live mode: real HTTP call, with a single retry on failure.
        var attempt = 0;
        Exception? lastError = null;
        while (attempt < 2)
        {
            attempt++;
            try
            {
                await SendHttpAsync(phone, message, options, ct);
                return;
            }
            catch (Exception ex)
            {
                lastError = ex;
                _logger.LogWarning(ex, "SMS send attempt {Attempt} to {Phone} failed", attempt, phone);
            }
        }

        _logger.LogError(lastError, "SMS send to {Phone} failed after {Attempts} attempts", phone, attempt);
    }

    private async Task SendHttpAsync(string phone, string message, SmsOptions options, CancellationToken ct)
    {
        var client = _httpClientFactory.CreateClient(HttpClientName);
        client.BaseAddress ??= new Uri(options.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);

        // NOTE: placeholder request shape — adjust field names/auth scheme to match the real provider.
        var payload = new
        {
            apiKey = options.ApiKey,
            sender = options.SenderName,
            phone,
            text = message,
        };

        using var response = await client.PostAsJsonAsync("/send", payload, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException(
                $"SMS provider returned {(int)response.StatusCode} {response.StatusCode}: {body}");
        }
    }
}
