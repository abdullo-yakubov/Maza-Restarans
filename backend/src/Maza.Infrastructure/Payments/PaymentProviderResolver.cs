using Maza.Application.Payments;

namespace Maza.Infrastructure.Payments;

/// <summary>
/// Default <see cref="IPaymentProviderResolver"/>: picks the registered <see cref="IPaymentProvider"/>
/// whose ProviderCode matches the requested code, falling back to "fake" (and otherwise the first
/// registered provider) when no code is supplied — preserving today's behavior for call sites that
/// haven't been updated yet to pass an explicit provider.
/// </summary>
public class PaymentProviderResolver : IPaymentProviderResolver
{
    private readonly Dictionary<string, IPaymentProvider> _providersByCode;
    private readonly IPaymentProvider _default;

    public PaymentProviderResolver(IEnumerable<IPaymentProvider> providers)
    {
        var list = providers.ToList();
        if (list.Count == 0)
        {
            throw new InvalidOperationException("No IPaymentProvider implementations are registered.");
        }

        _providersByCode = list.ToDictionary(p => p.ProviderCode, p => p, StringComparer.OrdinalIgnoreCase);
        _default = _providersByCode.TryGetValue("fake", out var fake) ? fake : list[0];
    }

    public IReadOnlyCollection<string> AvailableProviderCodes => _providersByCode.Keys;

    public IPaymentProvider Resolve(string? providerCode)
    {
        if (string.IsNullOrWhiteSpace(providerCode))
        {
            return _default;
        }

        if (_providersByCode.TryGetValue(providerCode, out var provider))
        {
            return provider;
        }

        throw new ArgumentException($"Unknown payment provider '{providerCode}'. Available: {string.Join(", ", _providersByCode.Keys)}.", nameof(providerCode));
    }
}
