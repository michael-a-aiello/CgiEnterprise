namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VaTask
{
    public string? TicketNumber { get; set; }

    public string? TicketDescription { get; set; }

    public string? TicketStatus { get; set; }

    public int? TaskSeq { get; set; }

    public string? MemberDisplayName { get; set; }

    public string? TaskDescription { get; set; }

    public string? TaskType { get; set; }

    public string? TaskStatus { get; set; }

    public string? PsaActivityCode { get; set; }

    public string? Application { get; set; }

    public string? CustomerApplicationNum { get; set; }

    public Guid TicketId { get; set; }

    public Guid TicketStatusId { get; set; }

    public Guid TaskId { get; set; }

    public Guid TaskTypeId { get; set; }

    public Guid TaskStatusId { get; set; }

    public Guid ActivityId { get; set; }

    public Guid ApplicationId { get; set; }
}
