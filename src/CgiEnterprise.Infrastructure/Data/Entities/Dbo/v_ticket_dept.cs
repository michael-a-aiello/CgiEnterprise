namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VTicketDept
{
    public string? MemberDisplayName { get; set; }

    public string? Department { get; set; }

    public string? TicketNumber { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? TicketType { get; set; }

    public string? ShortDescription { get; set; }

    public string? TicketStatus { get; set; }

    public string? CustomerApplicationNum { get; set; }

    public string? Application { get; set; }

    public Guid MemberId { get; set; }

    public Guid? DepartmentId { get; set; }

    public Guid TicketId { get; set; }

    public Guid TicketTypeId { get; set; }

    public Guid TicketStatusId { get; set; }

    public Guid ApplicationId { get; set; }
}
