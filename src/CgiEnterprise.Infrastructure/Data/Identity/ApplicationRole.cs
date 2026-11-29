using Microsoft.AspNetCore.Identity;

namespace CgiEnterprise.Infrastructure.Data.Identity;

// Maps to dbo.AspNetRoles. Matches the scaffolded AspNetRole columns with no extras.
public class ApplicationRole : IdentityRole<string>
{
}
