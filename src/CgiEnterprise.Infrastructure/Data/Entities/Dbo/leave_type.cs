namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class LeaveType
{
    public Guid LeaveTypeId { get; set; }

    public string? DisplayName { get; set; }

    public string? TrcCode { get; set; }

    public virtual ICollection<Leave1> Leave1S { get; set; } = new List<Leave1>();

    public virtual ICollection<Time1> Time1S { get; set; } = new List<Time1>();
}
