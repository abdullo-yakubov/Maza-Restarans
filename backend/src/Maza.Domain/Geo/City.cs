namespace Maza.Domain.Geo;

public class City
{
    public long Id { get; set; }
    public string NameRu { get; set; } = string.Empty;
    public string NameTj { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string RegionCode { get; set; } = string.Empty;

    public ICollection<District> Districts { get; set; } = new List<District>();
}
