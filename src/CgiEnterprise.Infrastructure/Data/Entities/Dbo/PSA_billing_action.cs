namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class PsaBillingAction
{
    public Guid PsaBillingActionId { get; set; }

    public string? DisplayName { get; set; }

    public int? Seq { get; set; }

    public int? ActiveInd { get; set; }

    public virtual ICollection<Activity1> Activity1S { get; set; } = new List<Activity1>();
}
