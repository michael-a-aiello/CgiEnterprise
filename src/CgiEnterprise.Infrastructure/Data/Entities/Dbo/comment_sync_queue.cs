namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class CommentSyncQueue
{
    public Guid QueueId { get; set; }

    public Guid CommentVersionId { get; set; }

    public string SyncStatus { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public string? ExternalReferenceId { get; set; }

    public virtual CommentVersion CommentVersion { get; set; } = null!;
}
