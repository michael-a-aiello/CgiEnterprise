namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VPoolMemberXref
{
    public string? Pool { get; set; }

    public string? Member { get; set; }

    public Guid PoolId { get; set; }

    public Guid MemberId { get; set; }

    public int? XrefActiveInd { get; set; }

    public int? PoolActiveInd { get; set; }

    public int? MemberActiveInd { get; set; }
}
