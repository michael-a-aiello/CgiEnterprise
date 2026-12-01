namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VaPoolApplicationXref
{
    public string? Application { get; set; }

    public string? Pool { get; set; }

    public Guid ApplicationId { get; set; }

    public Guid PoolId { get; set; }
}
