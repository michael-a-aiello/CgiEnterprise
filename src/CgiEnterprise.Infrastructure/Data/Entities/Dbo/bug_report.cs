namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class BugReport
{
    public int BugReportId { get; set; }

    public string? Title { get; set; }

    public string Module { get; set; } = null!;

    public string? DescriptionHtml { get; set; }

    public string? StepsHtml { get; set; }

    public string? ExpectedHtml { get; set; }

    public string? ActualHtml { get; set; }

    public byte Status { get; set; }

    public byte? Severity { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<BugAttachment> BugAttachments { get; set; } = new List<BugAttachment>();
}
