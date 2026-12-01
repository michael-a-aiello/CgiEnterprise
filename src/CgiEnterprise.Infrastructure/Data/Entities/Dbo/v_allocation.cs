namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VAllocation
{
    public DateTime? AllocationStartDate { get; set; }

    public DateTime? AllocationEndDate { get; set; }

    public int? AllocationWorkDays { get; set; }

    public int? AllocationHours { get; set; }

    public float? AllocationPercent { get; set; }

    public string? ProjectName { get; set; }

    public string? ProjectType { get; set; }

    public string? LmtProjectStatus { get; set; }

    public string? MemberName { get; set; }

    public string? Role { get; set; }

    public string? PsaActivityCode { get; set; }

    public int? ActiveInd { get; set; }

    public string? TicketNumber { get; set; }

    public string? TicketDescription { get; set; }

    public Guid AllocationId { get; set; }

    public Guid AssignmentId { get; set; }

    public Guid? LmtProjectId { get; set; }

    public Guid? MemberId { get; set; }

    public Guid? AssignmentRoleId { get; set; }

    public Guid? ActivityId { get; set; }

    public Guid TicketId { get; set; }
}
