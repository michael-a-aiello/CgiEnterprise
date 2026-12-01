namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VaPoolMemberXref
{
    public string? Pool { get; set; }

    public string? Member { get; set; }

    public Guid PoolId { get; set; }

    public Guid MemberId { get; set; }
}
