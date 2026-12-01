namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Pool
{
    public Guid PoolId { get; set; }

    public string? DisplayName { get; set; }

    public int? ActiveInd { get; set; }

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
}
