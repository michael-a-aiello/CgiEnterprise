namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class PoolMemberXref
{
    public Guid? PoolId { get; set; }

    public Guid? MemberId { get; set; }

    public int? ActiveInd { get; set; }

    public virtual Member1? Member { get; set; }

    public virtual Pool? Pool { get; set; }
}
