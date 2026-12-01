namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Psa
{
    public Guid PsaId { get; set; }

    public string? PsaProjectCode { get; set; }

    public string? DisplayName { get; set; }

    public Guid? CustomerId { get; set; }

    public int? ActiveInd { get; set; }

    public virtual ICollection<Activity1> Activity1S { get; set; } = new List<Activity1>();

    public virtual Customer? Customer { get; set; }
}
