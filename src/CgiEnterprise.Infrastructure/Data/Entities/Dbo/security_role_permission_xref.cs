namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class SecurityRolePermissionXref
{
    public Guid? SecurityRoleId { get; set; }

    public Guid? PermissionId { get; set; }

    public int? ActiveInd { get; set; }

    public virtual Permission? Permission { get; set; }

    public virtual SecurityRole? SecurityRole { get; set; }
}
