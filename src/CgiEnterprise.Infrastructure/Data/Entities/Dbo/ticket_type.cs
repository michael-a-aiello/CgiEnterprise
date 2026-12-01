namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class TicketType
{
    public Guid TicketTypeId { get; set; }

    public string? DisplayName { get; set; }

    public int? Seq { get; set; }

    public int? ActiveInd { get; set; }

    public virtual ICollection<Ticket1> Ticket1S { get; set; } = new List<Ticket1>();
}
