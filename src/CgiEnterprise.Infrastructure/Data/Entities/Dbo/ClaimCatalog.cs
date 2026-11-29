using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class ClaimCatalog
{
    public int ClaimId { get; set; }

    public string ClaimType { get; set; } = null!;

    public string ClaimValue { get; set; } = null!;

    public string NormalizedValue { get; set; } = null!;

    public string? DisplayName { get; set; }

    public string? Category { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedUtc { get; set; }

    public DateTime? UpdatedUtc { get; set; }

    public virtual ICollection<AspNetRoleClaim> AspNetRoleClaims { get; set; } = new List<AspNetRoleClaim>();
}
