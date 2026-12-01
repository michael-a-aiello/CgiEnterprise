namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VaMemberCustomerXref
{
    public string? MemberDisplayName { get; set; }

    public string? Customer { get; set; }

    public Guid MemberId { get; set; }

    public Guid CustomerId { get; set; }
}
