namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class SwivelUpdate
{
    public Guid SwivelId { get; set; }

    public Guid TicketId { get; set; }

    public int? TicketNumber { get; set; }

    public string? SnowId { get; set; }

    public string? UserId { get; set; }

    public string? UserName { get; set; }

    public string? SenderId { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ChangeDetail { get; set; }

    public Guid? ChangeId { get; set; }

    public string? ChangeData { get; set; }

    public bool ActiveInd { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? UpdatedByUser { get; set; }

    public string? CautComment { get; set; }

    public string? CreatedByUser { get; set; }

    public string? AuthorizedBy { get; set; }

    public DateTime? NewAuthorizedDate { get; set; }

    public DateTime? OriginalAuthorizedDate { get; set; }

    public string? CautReason { get; set; }

    public virtual SwivelChangeDetail? Change { get; set; }

    public virtual AspNetUser? Sender { get; set; }

    public virtual Ticket1 Ticket { get; set; } = null!;
}
