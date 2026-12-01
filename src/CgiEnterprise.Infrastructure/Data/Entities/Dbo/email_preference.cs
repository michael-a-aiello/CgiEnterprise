namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class EmailPreference
{
    public Guid PrefId { get; set; }

    public Guid? MemberId { get; set; }

    public Guid? EmailTypeId { get; set; }

    public int? ActiveInd { get; set; }

    public virtual EmailType? EmailType { get; set; }

    public virtual Member1? Member { get; set; }
}
