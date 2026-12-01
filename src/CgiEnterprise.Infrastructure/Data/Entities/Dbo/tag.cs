namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Tag
{
    public Guid TagId { get; set; }

    public Guid? TicketId { get; set; }

    public string? Tag1 { get; set; }

    public int? ActiveInd { get; set; }

    public virtual Ticket1? Ticket { get; set; }
}
