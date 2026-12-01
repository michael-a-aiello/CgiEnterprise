namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class PoolApplicationXref
{
    public Guid? PoolId { get; set; }

    public Guid? ApplicationId { get; set; }

    public int? ActiveInd { get; set; }

    public virtual Application1? Application { get; set; }

    public virtual Pool? Pool { get; set; }
}
