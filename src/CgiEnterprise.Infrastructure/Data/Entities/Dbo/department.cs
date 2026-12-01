namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Department
{
    public Guid DepartmentId { get; set; }

    public Guid? CustomerId { get; set; }

    public string? DisplayName { get; set; }

    public string? ShortName { get; set; }

    public int? Seq { get; set; }

    public int? ActiveInd { get; set; }

    public Guid? PoolId { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Pool? Pool { get; set; }

    public virtual ICollection<Ticket1> Ticket1S { get; set; } = new List<Ticket1>();
}
