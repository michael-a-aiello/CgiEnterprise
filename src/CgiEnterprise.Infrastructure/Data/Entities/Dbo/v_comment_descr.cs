namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VCommentDescr
{
    public string? TicketNumber { get; set; }

    public DateTime? CommentDate { get; set; }

    public string? CommentType { get; set; }

    public Guid? MemberId { get; set; }

    public string? CommentText { get; set; }
}
