namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VLmtProject
{
    public string? DisplayName { get; set; }

    public string? LmtProjectName { get; set; }

    public string? PsaActivityCode { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? LmtStatus { get; set; }

    public string? ProjectType { get; set; }

    public int? ActiveInd { get; set; }

    public Guid LmtProjectId { get; set; }

    public Guid? LmtProjectTypeId { get; set; }

    public Guid? TicketId { get; set; }

    public Guid? ActivityId { get; set; }

    public Guid? LmtStatusId { get; set; }
}
