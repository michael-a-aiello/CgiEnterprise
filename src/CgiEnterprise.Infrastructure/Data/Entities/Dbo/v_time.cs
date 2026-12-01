namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VTime
{
    public string? TicketNumber { get; set; }

    public string? CustomerTicket { get; set; }

    public string? ShortDescription { get; set; }

    public string? TicketType { get; set; }

    public string? MemberDisplayName { get; set; }

    public string? TaskType { get; set; }

    public string? TaskDescription { get; set; }

    public string? CustomerApplicationNum { get; set; }

    public string? Application { get; set; }

    public string? PsaProjectCode { get; set; }

    public string? PsaActivityCode { get; set; }

    public string? BillingAction { get; set; }

    public string? PsaName { get; set; }

    public string? CustomerName { get; set; }

    public DateTime? TsDate { get; set; }

    public int? TsMinutes { get; set; }

    public string? TsComment { get; set; }

    public Guid? TsUpdatedBy { get; set; }

    public DateTime? TsUpdatedDate { get; set; }

    public Guid TimeId { get; set; }

    public Guid? TaskId { get; set; }
}
