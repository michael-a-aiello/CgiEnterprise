using Microsoft.AspNetCore.Identity;

namespace CgiEnterprise.Infrastructure.Data.Identity;

// Maps to dbo.AspNetUserTokens. Matches the scaffolded AspNetUserToken columns with no extras.
public class ApplicationUserToken : IdentityUserToken<string>
{
}
