namespace Maza.Application.Auth;

public interface ISmsSender
{
    Task SendAsync(string phone, string message, CancellationToken ct = default);
}
