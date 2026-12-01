namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class SecurityRole
{
    public Guid SecurityRoleId { get; set; }

    public string? DisplayName { get; set; }

    public int? Seq { get; set; }

    public int? ActiveInd { get; set; }
}
