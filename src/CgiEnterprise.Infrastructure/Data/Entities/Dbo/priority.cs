namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Priority
{
    public Guid PriorityId { get; set; }

    public string? DisplayName { get; set; }

    public string? PriorityDescr { get; set; }

    public int? Seq { get; set; }

    public int? ActiveInd { get; set; }

    public virtual ICollection<Ticket1> Ticket1S { get; set; } = new List<Ticket1>();
}
