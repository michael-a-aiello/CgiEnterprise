namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VInquiry
{
    public string TimeType { get; set; } = null!;

    public string? MemberDisplayName { get; set; }

    public DateTime? TsDate { get; set; }

    public int? TsMinutes { get; set; }

    public decimal? TsHours { get; set; }

    public string? TsComment { get; set; }

    public string? Customer { get; set; }

    public string? PsaProjectCode { get; set; }

    public string? PsaDescription { get; set; }

    public string? ActivityCode { get; set; }

    public string? BillingAction { get; set; }

    public int? TicketNumber { get; set; }

    public string? CustomerTicket { get; set; }

    public string? TicketType { get; set; }

    public string? ShortDescription { get; set; }

    public string? TaskType { get; set; }

    public string? TaskDescription { get; set; }

    public int? TaskSeq { get; set; }

    public string? CustomerApplicationNum { get; set; }

    public string? Application { get; set; }
}
