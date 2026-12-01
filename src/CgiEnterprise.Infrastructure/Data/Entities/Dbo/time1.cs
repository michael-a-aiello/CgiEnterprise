namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Time1
{
    public Guid TimeId { get; set; }

    public Guid? TaskId { get; set; }

    public DateTime? TsDate { get; set; }

    public int? TsMinutes { get; set; }

    public string? TsComment { get; set; }

    public Guid? TsUpdatedBy { get; set; }

    public DateTime? TsUpdatedDate { get; set; }

    public Guid? TsEnteredBy { get; set; }

    public DateTime? TsEnteredDate { get; set; }

    public Guid? LeaveTypeId { get; set; }

    public Guid? MemberId { get; set; }

    public Guid? LeaveTypeIdBackup { get; set; }

    public virtual LeaveType? LeaveType { get; set; }

    public virtual Member1? Member { get; set; }

    public virtual Task1? Task { get; set; }

    public virtual Member1? TsEnteredByNavigation { get; set; }

    public virtual Member1? TsUpdatedByNavigation { get; set; }
}
