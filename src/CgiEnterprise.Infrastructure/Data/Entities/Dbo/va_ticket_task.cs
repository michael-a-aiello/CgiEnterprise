namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VaTicketTask
{
    public string? MemberDisplayName { get; set; }

    public string? TaskDescription { get; set; }

    public string? TicketNumber { get; set; }

    public string? ShortDescription { get; set; }

    public string? TicketStatus { get; set; }

    public string? Customer { get; set; }

    public string? PsaProjectCode { get; set; }

    public string? PsaActivityCode { get; set; }

    public string? BillingAction { get; set; }

    public Guid MemberId { get; set; }

    public Guid TaskId { get; set; }

    public Guid TicketId { get; set; }

    public Guid CustomerId { get; set; }

    public Guid PsaId { get; set; }

    public Guid ActivityId { get; set; }

    public Guid PsaBillingActionId { get; set; }
}
