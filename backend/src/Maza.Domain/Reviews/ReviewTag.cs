namespace Maza.Domain.Reviews;

public class ReviewTag
{
    public Guid ReviewId { get; set; }
    public Review? Review { get; set; }
    public string Tag { get; set; } = string.Empty;
}
