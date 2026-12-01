namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class CommentType
{
    public Guid CommentTypeId { get; set; }

    public string? DisplayName { get; set; }

    public int? Seq { get; set; }

    public int? ActiveInd { get; set; }

    public virtual ICollection<Comment1> Comment1S { get; set; } = new List<Comment1>();
}
