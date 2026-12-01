namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VaAssignment
{
    public int? TicketNumber { get; set; }

    public string? ProjectName { get; set; }

    public string? ProjectType { get; set; }

    public string? ProjectStatus { get; set; }

    public string? MemberName { get; set; }

    public string? Role { get; set; }

    public string? PsaActivityCode { get; set; }

    public int? ActiveInd { get; set; }

    public Guid AssignmentId { get; set; }

    public Guid? ProjectId { get; set; }

    public Guid? MemberId { get; set; }

    public Guid? AssignmentRoleId { get; set; }

    public Guid? ActivityId { get; set; }
}
