namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class CommentVersion
{
    public Guid CommentVersionId { get; set; }

    public Guid CommentId { get; set; }

    public int VersionNumber { get; set; }

    public string? CommentText { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? EditReason { get; set; }

    public bool IsDeleted { get; set; }

    public virtual Comment1 Comment { get; set; } = null!;

    public virtual CommentSyncQueue? CommentSyncQueue { get; set; }
}
