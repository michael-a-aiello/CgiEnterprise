namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Application1
{
    public Guid ApplicationId { get; set; }

    public Guid? ApplicationTypeId { get; set; }

    public Guid? CustomerId { get; set; }

    public string? CustomerApplicationNum { get; set; }

    public string? DisplayName { get; set; }

    public int? ActiveInd { get; set; }

    public int? FirstYearMaintenanceInd { get; set; }

    public virtual ApplicationType? ApplicationType { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<Task1> Task1S { get; set; } = new List<Task1>();

    public virtual ICollection<Ticket1> Ticket1S { get; set; } = new List<Ticket1>();
}
