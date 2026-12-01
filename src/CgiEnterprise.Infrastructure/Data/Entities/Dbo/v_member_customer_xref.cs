namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VMemberCustomerXref
{
    public string? MemberDisplayName { get; set; }

    public string? Customer { get; set; }

    public Guid MemberId { get; set; }

    public Guid CustomerId { get; set; }

    public int? XrefActiveInd { get; set; }

    public int? MemberActiveInd { get; set; }

    public int? CustomerActiveInd { get; set; }
}
