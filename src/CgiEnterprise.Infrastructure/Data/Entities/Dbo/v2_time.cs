namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class V2Time
{
    public string? C2Num { get; set; }

    public string? TicketDesc { get; set; }

    public int? TaskSeq { get; set; }

    public string? TaskType { get; set; }

    public string? MemberDisplayName { get; set; }

    public decimal? TsHours { get; set; }

    public string? PsaActivityCode { get; set; }

    public int? TsdTshId { get; set; }

    public int? TsdSeq { get; set; }

    public int? TsdCallId { get; set; }

    public int? TsdTaskId { get; set; }

    public string? TsdProjectId { get; set; }

    public string? TsdActivityId { get; set; }

    public string? TsdBillingAction { get; set; }

    public int? TsdEmplid { get; set; }

    public int? TsdNbrMin { get; set; }

    public DateTime? TshDate { get; set; }

    public string? TshClientId { get; set; }

    public Guid? MemberId { get; set; }

    public Guid? TicketId { get; set; }

    public Guid? TimeId { get; set; }

    public Guid? TaskId { get; set; }

    public DateTime? TsDate { get; set; }

    public int? TsMinutes { get; set; }

    public string? TsComment { get; set; }

    public Guid? TsUpdatedBy { get; set; }

    public DateTime? TsUpdatedDate { get; set; }
}
