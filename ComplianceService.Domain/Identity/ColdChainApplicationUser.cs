using ComplianceService.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace ComplianceService.Domain.Identity;

public class ColdChainApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

