namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Member1
{
    public Guid MemberId { get; set; }

    public string? MemberDisplayName { get; set; }

    public string? MemberFirstName { get; set; }

    public string? MemberLastName { get; set; }

    public string? MemberShortName { get; set; }

    public string? EnterpriseId { get; set; }

    public string? MemberEmail { get; set; }

    public string? MemberPsaNumber { get; set; }

    public string? MemberTaxLocation { get; set; }

    public int? PsaSyncEnabledInd { get; set; }

    public int? ActiveInd { get; set; }

    public DateOnly? TimesheetLockOverrideDate { get; set; }

    public virtual ICollection<EmailPreference> EmailPreferences { get; set; } = new List<EmailPreference>();

    public virtual ICollection<Leave1> Leave1S { get; set; } = new List<Leave1>();

    public virtual ICollection<Setting> Settings { get; set; } = new List<Setting>();

    public virtual ICollection<Task1> Task1S { get; set; } = new List<Task1>();

    public virtual ICollection<Ticket1> Ticket1ClosedByNavigations { get; set; } = new List<Ticket1>();

    public virtual ICollection<Ticket1> Ticket1ModifiedByNavigations { get; set; } = new List<Ticket1>();

    public virtual ICollection<Time1> Time1Members { get; set; } = new List<Time1>();

    public virtual ICollection<Time1> Time1TsEnteredByNavigations { get; set; } = new List<Time1>();

    public virtual ICollection<Time1> Time1TsUpdatedByNavigations { get; set; } = new List<Time1>();

    public virtual ICollection<Member1> Delegates { get; set; } = new List<Member1>();

    public virtual ICollection<Member1> Members { get; set; } = new List<Member1>();
}
