namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Caut1
{
    public Guid? CautId { get; set; }

    public Guid? TicketId { get; set; }

    public DateTime? CautDate { get; set; }

    public Guid? CautReasonId { get; set; }

    public string? CautAuthBy { get; set; }

    public string? CautComment { get; set; }

    public DateTime? CautGrantedDate { get; set; }

    public DateOnly? LastModifiedDate { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public string? LastModifiedBy { get; set; }

    public string? CreatedBy { get; set; }

    public string? CreatedByUserId { get; set; }

    public string? LastModifiedByUserId { get; set; }
}
