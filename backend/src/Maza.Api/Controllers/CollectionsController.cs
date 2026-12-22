using Maza.Application.Collections;
using Microsoft.AspNetCore.Mvc;

namespace Maza.Api.Controllers;

[ApiController]
[Route("api/v1/collections")]
public class CollectionsController : ControllerBase
{
    private readonly ICollectionsRepository _repository;

    public CollectionsController(ICollectionsRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetPublished(CancellationToken ct)
        => Ok(await _repository.GetPublishedAsync(ct));

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var collection = await _repository.GetByIdAsync(id, ct);
        return collection is null ? NotFound() : Ok(collection);
    }
}
