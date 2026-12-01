namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class MemberCustomerXref
{
    public Guid? MemberId { get; set; }

    public Guid? CustomerId { get; set; }

    public int? ActiveInd { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Member1? Member { get; set; }
}
