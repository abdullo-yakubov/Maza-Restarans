using Maza.Domain.Identity;

namespace Maza.Domain.Reviews;

public class ReviewReport
{
    public long Id { get; set; }
    public Guid ReviewId { get; set; }
    public Review? Review { get; set; }
    public Guid ReporterId { get; set; }
    public User? Reporter { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = "pending";
}
