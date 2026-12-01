namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VaDepartment
{
    public string? Department { get; set; }

    public string? Customer { get; set; }

    public string? ShortName { get; set; }

    public int? Seq { get; set; }

    public Guid DepartmentId { get; set; }

    public Guid CustomerId { get; set; }
}
