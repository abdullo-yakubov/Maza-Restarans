namespace Maza.Domain.Identity;

public class UserPreferences
{
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public long[] CuisineIds { get; set; } = Array.Empty<long>();
    public short? SpicyLevel { get; set; }
    public int? BudgetMin { get; set; }
    public int? BudgetMax { get; set; }
    public string[] Allergies { get; set; } = Array.Empty<string>();
}
