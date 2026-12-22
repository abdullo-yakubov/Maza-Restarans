namespace Maza.Application.Media;

public record SavedFile(string Url, string? ThumbnailUrl);

public interface IFileStorage
{
    Task<SavedFile> SaveAsync(Stream content, string fileName, string contentType, string mediaType, CancellationToken ct = default);
}
