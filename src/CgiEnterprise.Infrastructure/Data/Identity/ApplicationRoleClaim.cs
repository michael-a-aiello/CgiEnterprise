using Microsoft.AspNetCore.Identity;

namespace CgiEnterprise.Infrastructure.Data.Identity;

// Maps to dbo.AspNetRoleClaims. Adds the columns the scaffolded AspNetRoleClaim has beyond IdentityRoleClaim.
public class ApplicationRoleClaim : IdentityRoleClaim<string>
{
    public string? NormalizedName { get; set; }

    public string? DisplayName { get; set; }

    public int? ClaimId { get; set; }
}
