using Microsoft.AspNetCore.Identity;

namespace CgiEnterprise.Infrastructure.Data.Identity;

// Maps to dbo.AspNetUsers. Base properties match the scaffolded AspNetUser columns.
public class ApplicationUser : IdentityUser<string>
{
    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public int? ActiveInd { get; set; }

    public string? EnterpriseId { get; set; }

    public string? MemberPsaNumber { get; set; }

    public string? MemberTaxLocation { get; set; }

    public int? PsaSyncEnabledInd { get; set; }

    public string? ShortName { get; set; }
}
