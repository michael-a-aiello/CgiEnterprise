namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VAssignee
{
    public string? TicketNumber { get; set; }

    public Guid TicketId { get; set; }

    public string? Assignees { get; set; }
}
