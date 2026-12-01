namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class InquiryTemplate
{
    public Guid InquiryTemplateId { get; set; }

    public string Name { get; set; } = null!;

    public string QueryPayload { get; set; } = null!;

    public string? CreatedByUserId { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public string? UpdatedByUserId { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public bool IsDeleted { get; set; }
}
