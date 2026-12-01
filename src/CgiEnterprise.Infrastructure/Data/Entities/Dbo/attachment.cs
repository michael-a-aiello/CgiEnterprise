namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Attachment
{
    public Guid AttachmentId { get; set; }

    public Guid TicketId { get; set; }

    public string FileName { get; set; } = null!;

    public long Size { get; set; }

    public string FileType { get; set; } = null!;

    public DateTime DateUploaded { get; set; }

    public string UploadedBy { get; set; } = null!;
}
