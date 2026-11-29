using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class AspNetRoleClaim
{
    public string RoleId { get; set; } = null!;

    public string? ClaimType { get; set; }

    public string? ClaimValue { get; set; }

    public int Id { get; set; }

    public string? NormalizedName { get; set; }

    public string? DisplayName { get; set; }

    public int? ClaimId { get; set; }

    public virtual ClaimCatalog? Claim { get; set; }

    public virtual AspNetRole Role { get; set; } = null!;
}
