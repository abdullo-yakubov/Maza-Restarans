namespace Maza.Api.Contracts.Venues;

public class VenuesQueryParams
{
    public string? Q { get; set; }
    public string? Category { get; set; }
    public string[] Cuisine { get; set; } = Array.Empty<string>();
    public short? PriceLevel { get; set; }
    public int? MinPrice { get; set; }
    public int? MaxPrice { get; set; }
    public decimal? RatingMin { get; set; }
    public double? Lat { get; set; }
    public double? Lng { get; set; }
    public double? Radius { get; set; }
    public long? District { get; set; }
    public string? Purpose { get; set; }
    public string[] Features { get; set; } = Array.Empty<string>();
    public string? Dish { get; set; }
    public bool? Halal { get; set; }
    public bool? HasAlcohol { get; set; }
    public bool? OpenNow { get; set; }
    public bool? IsRamadanMenu { get; set; }
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class VenuesMapQueryParams
{
    public double MinLat { get; set; }
    public double MinLng { get; set; }
    public double MaxLat { get; set; }
    public double MaxLng { get; set; }
    public string? Category { get; set; }
    public string[] Cuisine { get; set; } = Array.Empty<string>();
    public short? PriceLevel { get; set; }
    public decimal? RatingMin { get; set; }
    public string? Purpose { get; set; }
    public string[] Features { get; set; } = Array.Empty<string>();
    public string? Dish { get; set; }
    public bool? Halal { get; set; }
    public bool? HasAlcohol { get; set; }
    public bool? OpenNow { get; set; }
    public bool? IsRamadanMenu { get; set; }
}
