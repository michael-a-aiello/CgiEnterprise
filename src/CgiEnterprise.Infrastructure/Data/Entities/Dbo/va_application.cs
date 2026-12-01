namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VaApplication
{
    public string? Application { get; set; }

    public string? ApplicationNum { get; set; }

    public string? ApplicationType { get; set; }

    public string? Customer { get; set; }

    public int? ActiveInd { get; set; }

    public Guid ApplicationId { get; set; }

    public Guid ApplicationTypeId { get; set; }

    public Guid CustomerId { get; set; }
}
