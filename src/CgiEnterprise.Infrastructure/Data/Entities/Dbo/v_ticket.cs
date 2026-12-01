namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VTicket
{
    public string? DisplayName { get; set; }

    public string? Priority { get; set; }

    public string? ShortDescription { get; set; }

    public string? CustomerTicket { get; set; }

    public string? TicketType { get; set; }

    public string? Department { get; set; }

    public string? Status { get; set; }

    public string? HoldReason { get; set; }

    public string? CustomerApplicationNum { get; set; }

    public string? Application { get; set; }

    public Guid? ProjectStatusId { get; set; }

    public int? LmtEnableInd { get; set; }

    public string? ProjectNumber { get; set; }

    public string? SrcaTicketNumber { get; set; }

    public int? PmoManagedInd { get; set; }

    public int? EstimatedHours { get; set; }

    public int? RequirementsMetScore { get; set; }

    public DateTime? ProjectStartDate { get; set; }

    public DateTime? ProjectEndDate { get; set; }

    public DateTime? ScheduledUatStartDate { get; set; }

    public DateTime? ScheduledDeploymentDate { get; set; }

    public string? Requestor { get; set; }

    public DateTime? ResolvedDate { get; set; }

    public string? ResolutionContactPerson { get; set; }

    public DateTime? ResolutionContactDate { get; set; }

    public string? ResolutionContactMethod { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ClosedDate { get; set; }

    public string? ClosedByName { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? ModifiedByName { get; set; }

    public DateTime? RequiredDate { get; set; }

    public DateTime? CarbDueDate { get; set; }

    public DateTime? ImplementationDate { get; set; }

    public DateTime? ProposalDeliveryDate { get; set; }

    public string? Customer { get; set; }

    public string? PsaCode { get; set; }

    public string? ActivityCode { get; set; }

    public Guid TicketId { get; set; }

    public Guid? TicketTypeId { get; set; }

    public Guid? PriorityId { get; set; }

    public Guid? DepartmentId { get; set; }

    public Guid? TicketStatusId { get; set; }

    public Guid? ApplicationId { get; set; }

    public Guid? HoldReasonId { get; set; }

    public Guid? ClosedBy { get; set; }

    public Guid? ModifiedBy { get; set; }

    public Guid? ActivityId { get; set; }

    public Guid? ResolutionContactMethodId { get; set; }
}
