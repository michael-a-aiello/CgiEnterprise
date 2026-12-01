namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class BugAttachment
{
    public Guid AttachmentId { get; set; }

    public int BugReportId { get; set; }

    public string FileName { get; set; } = null!;

    public string StoredFileName { get; set; } = null!;

    public string RelativePath { get; set; } = null!;

    public string? ContentType { get; set; }

    public long SizeBytes { get; set; }

    public DateTime UploadedAt { get; set; }

    public string? UploadedBy { get; set; }

    public virtual BugReport BugReport { get; set; } = null!;
}
