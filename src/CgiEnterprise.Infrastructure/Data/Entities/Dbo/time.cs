namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Time
{
    public int? TsdTshId { get; set; }

    public int? TsdSeq { get; set; }

    public int? TsdCallId { get; set; }

    public int? TsdTaskId { get; set; }

    public string? TsdProjectId { get; set; }

    public string? TsdActivityId { get; set; }

    public string? TsdBillingAction { get; set; }

    public string? TsdEmplid { get; set; }

    public int? TsdNbrMin { get; set; }

    public DateTime? TshDate { get; set; }

    public string? TshClientId { get; set; }

    public string? TsdComment { get; set; }

    public DateTime? TsdDateEntered { get; set; }

    public string? TsdEnteredBy { get; set; }

    public DateTime? TsdDateMod { get; set; }

    public string? TsdLastModifBy { get; set; }

    public Guid? MemberId { get; set; }

    public Guid? TicketId { get; set; }

    public Guid? TimeId { get; set; }

    public Guid? TaskId { get; set; }

    public DateTime? TsDate { get; set; }

    public int? TsMinutes { get; set; }

    public string? TsComment { get; set; }

    public Guid? TsEnteredBy { get; set; }

    public DateTime? TsEnteredDate { get; set; }

    public Guid? TsUpdatedBy { get; set; }

    public DateTime? TsUpdatedDate { get; set; }
}
