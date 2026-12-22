namespace Maza.Domain.Catalog;

public class Feature
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string NameTj { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? Icon { get; set; }
}
