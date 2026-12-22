using Maza.Domain.Common;
using Maza.Domain.Geo;

namespace Maza.Domain.Identity;

public class User : AuditableGuidEntity
{
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Nickname { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public short Level { get; set; } = 1;
    public bool IsExpert { get; set; }
    public string Locale { get; set; } = "ru";
    public string Theme { get; set; } = "system";
    public long? DefaultCityId { get; set; }
    public City? DefaultCity { get; set; }
    public string Status { get; set; } = "active";

    public ICollection<UserAuthMethod> AuthMethods { get; set; } = new List<UserAuthMethod>();
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public UserPreferences? Preferences { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
