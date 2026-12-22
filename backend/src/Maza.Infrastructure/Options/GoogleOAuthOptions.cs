namespace Maza.Infrastructure.Options;

public class GoogleOAuthOptions
{
    public const string SectionName = "Authentication:Google";

    public string ClientId { get; set; } = string.Empty;
}
