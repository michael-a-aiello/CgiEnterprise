namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class MemberDepartmentXref
{
    public Guid? MemberId { get; set; }

    public Guid? DepartmentId { get; set; }

    public int? ActiveInd { get; set; }

    public virtual Department? Department { get; set; }

    public virtual Member1? Member { get; set; }
}
