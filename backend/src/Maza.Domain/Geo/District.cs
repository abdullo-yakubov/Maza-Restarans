namespace Maza.Domain.Geo;

public class District
{
    public long Id { get; set; }
    public long CityId { get; set; }
    public City? City { get; set; }
    public string NameRu { get; set; } = string.Empty;
    public string NameTj { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
}
