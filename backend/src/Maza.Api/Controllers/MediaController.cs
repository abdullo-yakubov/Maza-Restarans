using System.Security.Claims;
using Maza.Application.Media;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/media")]
public class MediaController : ControllerBase
{
    private readonly MediaService _mediaService;

    public MediaController(MediaService mediaService)
    {
        _mediaService = mediaService;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    [RequestSizeLimit(60 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload([FromForm] string type, IFormFile file, CancellationToken ct)
    {
        using var stream = file.OpenReadStream();
        var result = await _mediaService.UploadAsync(CurrentUserId, type, file.FileName, file.ContentType, file.Length, stream, ct);
        return Created(result.Url, new { mediaId = result.MediaId, url = result.Url, thumbnailUrl = result.ThumbnailUrl });
    }
}
