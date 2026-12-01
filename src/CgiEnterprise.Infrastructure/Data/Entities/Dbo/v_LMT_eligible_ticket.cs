namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VLmtEligibleTicket
{
    public string? DisplayName { get; set; }

    public string? ShortDescription { get; set; }

    public string? PsaActivityCode { get; set; }

    public DateTime? ProjectStartDate { get; set; }

    public DateTime? ProjectEndDate { get; set; }

    public Guid TicketId { get; set; }

    public Guid ActivityId { get; set; }
}
