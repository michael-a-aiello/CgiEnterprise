namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Comment
{
    public int? CallId { get; set; }

    public string? SourceField { get; set; }

    public int? TextLength { get; set; }

    public Guid? CommentId { get; set; }

    public Guid? TicketId { get; set; }

    public Guid? CommentTypeId { get; set; }

    public DateTime? CommentTime { get; set; }

    public int? CommentSeq { get; set; }

    public Guid? CommentMemberId { get; set; }

    public string? CommentText { get; set; }
}
