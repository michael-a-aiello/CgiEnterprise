namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Permission
{
    public Guid PermissionId { get; set; }

    public string? DisplayName { get; set; }

    public int? Seq { get; set; }

    public int? ActiveInd { get; set; }
}
