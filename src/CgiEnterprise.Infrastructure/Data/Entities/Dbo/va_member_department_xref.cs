namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VaMemberDepartmentXref
{
    public string? Member { get; set; }

    public string? Department { get; set; }

    public Guid MemberId { get; set; }

    public Guid DepartmentId { get; set; }
}
