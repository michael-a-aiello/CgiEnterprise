namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class FkModificationLog
{
    public long LogId { get; set; }

    public DateTime RunAt { get; set; }

    public string FkName { get; set; } = null!;

    public string ParentSchema { get; set; } = null!;

    public string ParentTable { get; set; } = null!;

    public bool? CreatedCascade { get; set; }

    public string? Note { get; set; }
}
