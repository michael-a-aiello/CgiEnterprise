namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Activity
{
    public int? LangId { get; set; }

    public string? LangText { get; set; }

    public int? Active { get; set; }

    public Guid? ActivityId { get; set; }

    public string? PsaActivityCode { get; set; }

    public Guid? PsaId { get; set; }

    public Guid? PsaBillingActionId { get; set; }

    public int? ActiveInd { get; set; }
}
