namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Member
{
    public int? ClientId { get; set; }

    public string? ClientLastName { get; set; }

    public string? ClientFirstName { get; set; }

    public string? ClientUserName { get; set; }

    public string? ClientUserdef1 { get; set; }

    public string? ClientEMail { get; set; }

    public int? ClientFlags { get; set; }

    public Guid? MemberId { get; set; }

    public string? MemberDisplayName { get; set; }

    public string? MemberFirstName { get; set; }

    public string? MemberLastName { get; set; }

    public string? MemberShortName { get; set; }

    public string? EnterpriseId { get; set; }

    public string? MemberEmail { get; set; }

    public string? MemberPsaNumber { get; set; }

    public string? MemberTaxLocation { get; set; }

    public int? PsaSyncEnabled { get; set; }

    public int? ActiveInd { get; set; }
}
