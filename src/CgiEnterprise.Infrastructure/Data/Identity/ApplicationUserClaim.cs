using Microsoft.AspNetCore.Identity;

namespace CgiEnterprise.Infrastructure.Data.Identity;

// Maps to dbo.AspNetUserClaims. Matches the scaffolded AspNetUserClaim columns with no extras.
public class ApplicationUserClaim : IdentityUserClaim<string>
{
}
