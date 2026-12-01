namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Ticket
{
    public int? CallId { get; set; }

    public int? CallLstCallprio { get; set; }

    public string? CallSummary { get; set; }

    public string? CudEnpointCaseNumber { get; set; }

    public int? CallLstCallcat { get; set; }

    public int? CallClientId { get; set; }

    public int? CallLstQueue { get; set; }

    public int? CallLstCallstat { get; set; }

    public int? CallIvProductId { get; set; }

    public string? CudInternalReference { get; set; }

    public string? CallUserdef6 { get; set; }

    public int? CudPmoManaged { get; set; }

    public decimal? CudEstimatedCost { get; set; }

    public int? CudRequirementsMetScore { get; set; }

    public DateTime? CallDateScheduled { get; set; }

    public DateTime? CallDatePromise { get; set; }

    public DateTime? CudNonCritSched1 { get; set; }

    public DateTime? CudNonCritSched2 { get; set; }

    public string? CallUserdef3 { get; set; }

    public string? CudResolutionName { get; set; }

    public DateTime? CudResolutionDate { get; set; }

    public int? CudResolutionMethod { get; set; }

    public int? CudResolutionNoResponse { get; set; }

    public DateTime? CudCompletedDate { get; set; }

    public DateTime? CudAcceptDate { get; set; }

    public DateTime? CudDispatchedDate { get; set; }

    public DateTime? CallDateCompleted { get; set; }

    public int? CallClosedBy { get; set; }

    public DateTime? CudDateRequired { get; set; }

    public DateTime? CudCabDueDate { get; set; }

    public DateTime? CudImplementationDate { get; set; }

    public DateTime? CudProposaldelivererydate { get; set; }

    public DateTime? CallDateMod { get; set; }

    public int? CallLastModifBy { get; set; }

    public DateTime? CallDateEntered { get; set; }

    public int? CudMandate { get; set; }

    public int? CudActivity { get; set; }

    public int? CudBillable { get; set; }

    public Guid? TicketId { get; set; }

    public string? DisplayName { get; set; }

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
}
