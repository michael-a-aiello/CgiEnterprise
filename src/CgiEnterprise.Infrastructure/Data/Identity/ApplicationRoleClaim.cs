using Microsoft.AspNetCore.Identity;

namespace CgiEnterprise.Infrastructure.Data.Identity;

public class ApplicationRoleClaim : IdentityRoleClaim<string>
{
    public string? NormalizedName { get; set; }

    public string? DisplayName { get; set; }

    public int? ClaimId { get; set; }
}
