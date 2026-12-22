namespace Maza.Infrastructure.Options;

public class AppleOAuthOptions
{
    public const string SectionName = "Authentication:Apple";

    /// <summary>Apple "aud" claim: the Services ID / bundle ID registered with Sign in with Apple.</summary>
    public string ClientId { get; set; } = string.Empty;
}
