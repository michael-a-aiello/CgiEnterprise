namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VSecurity
{
    public string? MemberDisplayName { get; set; }

    public string? SecurityRole { get; set; }

    public string? Permission { get; set; }

    public Guid MemberId { get; set; }

    public Guid SecurityRoleId { get; set; }

    public Guid PermissionId { get; set; }
}
