namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VaActivity
{
    public string? Customer { get; set; }

    public string? PsaName { get; set; }

    public string? PsaCode { get; set; }

    public string? PsaActivityCode { get; set; }

    public string? PsaBillingAction { get; set; }

    public Guid ActivityId { get; set; }

    public Guid PsaId { get; set; }

    public Guid PsaBillingActionId { get; set; }

    public Guid CustomerId { get; set; }
}
