namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class SwivelChangeDetail
{
    public Guid ChangeId { get; set; }

    public string? ChangeType { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ICollection<SwivelUpdate> SwivelUpdates { get; set; } = new List<SwivelUpdate>();
}
