namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Ticket1
{
    public Guid TicketId { get; set; }

    public int? DisplayName { get; set; }

    public Guid? PriorityId { get; set; }

    public string? ShortDescription { get; set; }

    public string? LongDescription { get; set; }

    public string? CustomerTicket { get; set; }

    public Guid? TicketTypeId { get; set; }

    public Guid? DepartmentId { get; set; }

    public Guid? TicketStatusId { get; set; }

    public Guid? HoldReasonId { get; set; }

    public Guid? ActivityId { get; set; }

    public Guid? ApplicationId { get; set; }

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

    public Guid? ResolutionContactMethodId { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ClosedDate { get; set; }

    public Guid? ClosedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public Guid? ModifiedBy { get; set; }

    public DateTime? RequiredDate { get; set; }

    public DateTime? CarbDueDate { get; set; }

    public DateTime? ImplementationDate { get; set; }

    public DateTime? ProposalDeliveryDate { get; set; }

    public Guid? RequirementsMetId { get; set; }

    public bool NoResponseInd { get; set; }

    public DateTime? DueDate { get; set; }

    public bool NeedQaAssistanceInd { get; set; }

    public virtual ICollection<TicketChangeHistory> TicketChangeHistories { get; set; } = new List<TicketChangeHistory>();

    public virtual Activity1? Activity { get; set; }

    public virtual Application1? Application { get; set; }

    public virtual Member1? ClosedByNavigation { get; set; }

    public virtual ICollection<Comment1> Comment1S { get; set; } = new List<Comment1>();

    public virtual Department? Department { get; set; }

    public virtual HoldReason? HoldReason { get; set; }

    public virtual Member1? ModifiedByNavigation { get; set; }

    public virtual Priority? Priority { get; set; }

    public virtual ProjectStatus1? ProjectStatus { get; set; }

    public virtual RequirementsMetScore? RequirementsMet { get; set; }

    public virtual ResolutionContactMethod? ResolutionContactMethod { get; set; }

    public virtual ICollection<SwivelUpdate> SwivelUpdates { get; set; } = new List<SwivelUpdate>();

    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();

    public virtual ICollection<Task1> Task1S { get; set; } = new List<Task1>();

    public virtual TicketStatus? TicketStatus { get; set; }

    public virtual TicketType? TicketType { get; set; }
}
