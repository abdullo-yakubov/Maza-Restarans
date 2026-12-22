namespace Maza.Application.Payments;

/// <summary>
/// Resolves the correct <see cref="IPaymentProvider"/> implementation for a given provider code
/// (alif_mobi | korti_milli | fake). Mirrors the IEnumerable&lt;IOAuthProvider&gt; precedent used for
/// Google/Apple OAuth: every concrete provider is registered against the shared interface and this
/// resolver picks the right one by its <see cref="IPaymentProvider.ProviderCode"/>.
/// </summary>
public interface IPaymentProviderResolver
{
    /// <summary>Resolves a provider by code. Falls back to the default provider if <paramref name="providerCode"/> is null/empty.</summary>
    IPaymentProvider Resolve(string? providerCode);

    /// <summary>All registered provider codes, for validation/diagnostics.</summary>
    IReadOnlyCollection<string> AvailableProviderCodes { get; }
}
