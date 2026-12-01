namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Leave1
{
    public Guid LeaveId { get; set; }

    public Guid? LeaveTypeId { get; set; }

    public Guid? MemberId { get; set; }

    public virtual LeaveType? LeaveType { get; set; }

    public virtual Member1? Member { get; set; }
}
