using Microsoft.AspNetCore.Identity;

namespace CgiEnterprise.Infrastructure.Data.Identity;

// Maps to dbo.AspNetUserRoles. Matches the scaffolded AspNetUserRole columns with no extras.
public class ApplicationUserRole : IdentityUserRole<string>
{
}
