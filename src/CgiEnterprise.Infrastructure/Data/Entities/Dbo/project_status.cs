namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class ProjectStatus
{
    public Guid ProjectStatusId { get; set; }

    public string? DisplayName { get; set; }

    public int? Seq { get; set; }

    public int? ActiveInd { get; set; }
}
