namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Leave
{
    public DateTime? TshDate { get; set; }

    public string? TshClientId { get; set; }

    public int? TsdLstTstype { get; set; }

    public string? LangItemDataText { get; set; }

    public string? TsdComment { get; set; }

    public DateTime? TsdDateEntered { get; set; }

    public string? TsdEnteredBy { get; set; }

    public DateTime? TsdDateMod { get; set; }

    public string? TsdLastModifBy { get; set; }

    public float? TsdNbrMin { get; set; }

    public Guid? LeaveTypeId { get; set; }

    public string? LeaveDisplayName { get; set; }

    public Guid? TimeId { get; set; }

    public Guid? LeaveId { get; set; }

    public DateTime? TsDate { get; set; }

    public int? TsMinutes { get; set; }

    public string? TsComment { get; set; }

    public Guid? TsEnteredBy { get; set; }

    public DateTime? TsEnteredDate { get; set; }

    public Guid? TsUpdatedBy { get; set; }

    public DateTime? TsUpdatedDate { get; set; }

    public Guid? MemberId { get; set; }

    public string? MemberDisplayName { get; set; }

    public string? DisplayName { get; set; }

    public string? TrcCode { get; set; }

    public virtual Member1? Member { get; set; }

    public virtual Member1? TsEnteredByNavigation { get; set; }

    public virtual Member1? TsUpdatedByNavigation { get; set; }
}
