namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Caut
{
    public int? CudCallId { get; set; }

    public int? CudExtendedTfReason { get; set; }

    public DateTime? CudAgreedUponTimeframe { get; set; }

    public Guid? CautId { get; set; }

    public Guid? TicketId { get; set; }

    public DateTime? CautDate { get; set; }

    public Guid? CautReasonId { get; set; }

    public string? CautComment { get; set; }

    public string? CautAuthBy { get; set; }
}
