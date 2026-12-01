namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VaAmProject
{
    public int? K2Number { get; set; }

    public string? ProjectName { get; set; }

    public string? PsaActivityCode { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? ProjectStatus { get; set; }

    public string? ProjectType { get; set; }

    public string? ProjectManager { get; set; }

    public Guid ProjectId { get; set; }

    public Guid? ProjectTypeId { get; set; }

    public Guid? TicketId { get; set; }

    public Guid? ActivityId { get; set; }

    public Guid? ProjectStatusId { get; set; }

    public Guid MemberId { get; set; }
}
