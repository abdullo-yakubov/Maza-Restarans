using Maza.Domain.Common;
using Maza.Domain.Identity;

namespace Maza.Domain.Bookings;

public class Payment : AuditableGuidEntity
{
    public Guid PayerId { get; set; }
    public User? Payer { get; set; }
    public int Amount { get; set; }
    public string Currency { get; set; } = "TJS";
    public string Provider { get; set; } = "fake"; // alif|korti_milli|ds|eskhata|fake
    public string? ProviderRef { get; set; }
    public string Status { get; set; } = "pending"; // pending|succeeded|failed|refunded
}
