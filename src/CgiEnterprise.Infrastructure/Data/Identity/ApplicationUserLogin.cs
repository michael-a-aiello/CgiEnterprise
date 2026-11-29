using Microsoft.AspNetCore.Identity;

namespace CgiEnterprise.Infrastructure.Data.Identity;

// Maps to dbo.AspNetUserLogins. Matches the scaffolded AspNetUserLogin columns with no extras.
public class ApplicationUserLogin : IdentityUserLogin<string>
{
}
