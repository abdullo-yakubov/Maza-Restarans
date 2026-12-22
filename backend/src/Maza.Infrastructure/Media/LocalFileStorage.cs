using Maza.Application.Media;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace Maza.Infrastructure.Media;

// Chosen for local/dev simplicity over an S3/MinIO-compatible store; IFileStorage keeps the
// review/media flow decoupled so swapping in a real object store later needs no caller changes.
public class LocalFileStorage : IFileStorage
{
    private readonly LocalFileStorageOptions _options;

    public LocalFileStorage(IOptions<LocalFileStorageOptions> options)
    {
        _options = options.Value;
    }

    public async Task<SavedFile> SaveAsync(Stream content, string fileName, string contentType, string mediaType, CancellationToken ct = default)
    {
        Directory.CreateDirectory(_options.RootPath);
        var thumbsDir = Path.Combine(_options.RootPath, "thumbs");
        Directory.CreateDirectory(thumbsDir);

        var ext = Path.GetExtension(fileName);
        var storedName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(_options.RootPath, storedName);

        using (var fileStream = File.Create(fullPath))
        {
            await content.CopyToAsync(fileStream, ct);
        }

        string? thumbnailUrl = null;
        if (mediaType == "photo")
        {
            var thumbName = $"thumb_{storedName}";
            var thumbPath = Path.Combine(thumbsDir, thumbName);
            using (var image = await Image.LoadAsync(fullPath, ct))
            {
                image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(320, 320) }));
                await image.SaveAsync(thumbPath, ct);
            }
            thumbnailUrl = $"{_options.PublicBaseUrl}/thumbs/{thumbName}";
        }

        var url = $"{_options.PublicBaseUrl}/{storedName}";
        return new SavedFile(url, thumbnailUrl);
    }
}
