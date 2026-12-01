namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VaCaut
{
    public string? Ticket { get; set; }

    public string? TicketStatus { get; set; }

    public string? CautReason { get; set; }

    public DateTime? CautDate { get; set; }

    public string? CautAuthBy { get; set; }

    public string? CautComment { get; set; }

    public Guid TicketId { get; set; }

    public Guid CautReasonId { get; set; }
}
