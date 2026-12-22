namespace Maza.Application.Geo;

public record CityDto(long Id, string NameRu, string NameTj, string NameEn);

public record DistrictDto(long Id, long CityId, string NameRu, string NameTj, string NameEn);

public interface IGeoDictionaryRepository
{
    Task<IReadOnlyList<CityDto>> GetCitiesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<DistrictDto>> GetDistrictsAsync(long? cityId, CancellationToken ct = default);
}
