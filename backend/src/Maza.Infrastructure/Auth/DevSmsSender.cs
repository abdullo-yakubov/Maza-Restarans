using Maza.Application.Auth;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Maza.Infrastructure.Auth;

public class DevSmsSender : ISmsSender
{
    private readonly ILogger<DevSmsSender> _logger;
    private readonly IHostEnvironment _env;

    public DevSmsSender(ILogger<DevSmsSender> logger, IHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }

    public Task SendAsync(string phone, string message, CancellationToken ct = default)
    {
        if (_env.IsDevelopment())
        {
            _logger.LogInformation("[DevSmsSender] SMS to {Phone}: {Message}", phone, message);
        }
        else
        {
            _logger.LogInformation("[DevSmsSender] SMS dispatched to {Phone}", phone);
        }
        return Task.CompletedTask;
    }
}
