namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Comment1
{
    public Guid CommentId { get; set; }

    public Guid? TicketId { get; set; }

    public Guid? CommentTypeId { get; set; }

    public string? CommentText { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? CommentModified { get; set; }

    public DateTime? CommentCreated { get; set; }

    public bool Internal { get; set; }

    public Guid? CurrentVersionId { get; set; }

    public DateTime? LockedAt { get; set; }

    public string? LockedBy { get; set; }

    public virtual CommentType? CommentType { get; set; }

    public virtual ICollection<CommentVersion> CommentVersions { get; set; } = new List<CommentVersion>();

    public virtual Ticket1? Ticket { get; set; }
}
