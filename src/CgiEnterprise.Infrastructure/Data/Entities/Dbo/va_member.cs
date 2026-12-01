namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VaMember
{
    public string? MemberDisplayName { get; set; }

    public string? MemberFirstName { get; set; }

    public string? MemberLastName { get; set; }

    public string? MemberShortName { get; set; }

    public string? EnterpriseId { get; set; }

    public string? MemberEmail { get; set; }

    public string? MemberPsaNumber { get; set; }

    public string? MemberTaxLocation { get; set; }

    public int? PsaSyncEnabledInd { get; set; }

    public Guid MemberId { get; set; }
}
