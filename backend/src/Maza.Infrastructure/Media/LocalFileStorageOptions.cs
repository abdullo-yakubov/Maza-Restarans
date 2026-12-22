namespace Maza.Infrastructure.Media;

public class LocalFileStorageOptions
{
    public const string SectionName = "FileStorage";

    public string RootPath { get; set; } = "uploads";
    public string PublicBaseUrl { get; set; } = "/uploads";
}
