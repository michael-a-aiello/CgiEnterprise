namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Customer
{
    public Guid CustomerId { get; init; }

    public string? DisplayName { get; init; }

    public int? ActiveInd { get; init; }

    public virtual ICollection<Psa> PsAs { get; init; } = new List<Psa>();

    public virtual ICollection<Application1> Application1S { get; init; } = new List<Application1>();

    public virtual ICollection<Department> Departments { get; init; } = new List<Department>();
}
