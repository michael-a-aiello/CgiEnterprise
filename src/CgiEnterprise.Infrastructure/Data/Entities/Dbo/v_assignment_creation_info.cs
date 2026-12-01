namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VAssignmentCreationInfo
{
    public Guid ProjectId { get; set; }

    public Guid TicketId { get; set; }

    public Guid? PsaId { get; set; }

    public Guid? ActivityId { get; set; }

    public string? ProjectName { get; set; }

    public string? CustomerName { get; set; }

    public string? PsaActivityCode { get; set; }

    public string? BillingAction { get; set; }

    public string PsaCode { get; set; } = null!;

    public Guid? CustomerId { get; set; }
}
