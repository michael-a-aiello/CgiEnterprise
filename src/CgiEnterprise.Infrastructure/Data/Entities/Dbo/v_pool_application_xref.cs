namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VPoolApplicationXref
{
    public string? Application { get; set; }

    public string? Pool { get; set; }

    public Guid ApplicationId { get; set; }

    public Guid PoolId { get; set; }

    public int? XrefActiveInd { get; set; }

    public int? ApplicationActiveInd { get; set; }

    public int? PoolActiveInd { get; set; }
}
