namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class SecurityRoleMemberXref
{
    public Guid? SecurityRoleId { get; set; }

    public Guid? MemberId { get; set; }

    public int? ActiveInd { get; set; }

    public virtual Member1? Member { get; set; }

    public virtual SecurityRole? SecurityRole { get; set; }
}
