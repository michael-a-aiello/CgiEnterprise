namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class ApplicationType
{
    public Guid ApplicationTypeId { get; set; }

    public string? DisplayName { get; set; }

    public int? Seq { get; set; }

    public int? ActiveInd { get; set; }

    public virtual ICollection<Application1> Application1S { get; set; } = new List<Application1>();
}
