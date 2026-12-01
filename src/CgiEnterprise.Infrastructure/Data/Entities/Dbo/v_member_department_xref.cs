namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VMemberDepartmentXref
{
    public string? Member { get; set; }

    public string? Department { get; set; }

    public Guid MemberId { get; set; }

    public Guid DepartmentId { get; set; }

    public int? XrefActiveInd { get; set; }

    public int? MemberActiveInd { get; set; }

    public int? DepartmentActiveInd { get; set; }
}
