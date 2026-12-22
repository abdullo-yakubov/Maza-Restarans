namespace Maza.Application.Media;

public record UploadedMediaResult(Guid MediaId, string Url, string? ThumbnailUrl);

public class MediaService
{
    private static readonly Dictionary<string, (long MaxBytes, string[] ContentTypes)> Rules = new()
    {
        ["photo"] = (10 * 1024 * 1024, new[] { "image/jpeg", "image/png", "image/webp" }),
        ["video"] = (50 * 1024 * 1024, new[] { "video/mp4", "video/webm" }),
        ["voice"] = (5 * 1024 * 1024, new[] { "audio/mpeg", "audio/ogg", "audio/webm", "audio/wav", "audio/mp4" }),
    };

    private readonly IFileStorage _fileStorage;
    private readonly IMediaAssetRepository _repository;

    public MediaService(IFileStorage fileStorage, IMediaAssetRepository repository)
    {
        _fileStorage = fileStorage;
        _repository = repository;
    }

    public async Task<UploadedMediaResult> UploadAsync(
        Guid userId, string type, string fileName, string contentType, long length, Stream content, CancellationToken ct = default)
    {
        if (!Rules.TryGetValue(type, out var rule))
        {
            throw new MediaValidationException($"Unsupported media type '{type}'. Allowed: photo, video, voice.");
        }

        if (length > rule.MaxBytes)
        {
            throw new MediaValidationException($"File exceeds the maximum size of {rule.MaxBytes / (1024 * 1024)}MB for type '{type}'.");
        }

        if (!rule.ContentTypes.Contains(contentType))
        {
            throw new MediaValidationException($"Content type '{contentType}' is not allowed for media type '{type}'.");
        }

        var saved = await _fileStorage.SaveAsync(content, fileName, contentType, type, ct);
        var asset = await _repository.CreateAsync(userId, type, saved.Url, saved.ThumbnailUrl, ct);
        return new UploadedMediaResult(asset.Id, asset.Url, asset.ThumbnailUrl);
    }
}
