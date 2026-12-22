namespace Maza.Domain.Reviews;

public class ReviewMedia
{
    public long Id { get; set; }
    public Guid ReviewId { get; set; }
    public Review? Review { get; set; }
    public string Type { get; set; } = "photo";
    public string Url { get; set; } = string.Empty;
}
