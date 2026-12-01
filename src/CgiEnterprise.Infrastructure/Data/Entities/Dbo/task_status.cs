namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class TaskStatus
{
    public Guid TaskStatusId { get; set; }

    public string? DisplayName { get; set; }

    public int? Seq { get; set; }

    public int? ActiveInd { get; set; }

    public virtual ICollection<Task1> Task1S { get; set; } = new List<Task1>();
}
