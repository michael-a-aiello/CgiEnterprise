namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class EmailType
{
    public Guid EmailTypeId { get; set; }

    public string? DisplayName { get; set; }

    public int? ActiveInd { get; set; }

    public virtual ICollection<EmailPreference> EmailPreferences { get; set; } = new List<EmailPreference>();
}
