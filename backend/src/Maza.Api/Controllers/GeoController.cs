using Maza.Application.Geo;
using Microsoft.AspNetCore.Mvc;

namespace Maza.Api.Controllers;

[ApiController]
[Route("api/v1")]
public class GeoController : ControllerBase
{
    private readonly IGeoDictionaryRepository _repository;

    public GeoController(IGeoDictionaryRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("cities")]
    public async Task<IActionResult> GetCities(CancellationToken ct)
        => Ok(await _repository.GetCitiesAsync(ct));

    [HttpGet("districts")]
    public async Task<IActionResult> GetDistricts([FromQuery] long? cityId, CancellationToken ct)
        => Ok(await _repository.GetDistrictsAsync(cityId, ct));
}
