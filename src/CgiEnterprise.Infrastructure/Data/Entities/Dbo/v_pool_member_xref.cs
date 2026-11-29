using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_pool_member_xref
{
    public string? pool { get; set; }

    public string? member { get; set; }

    public Guid pool_id { get; set; }

    public Guid member_id { get; set; }

    public int? xref_active_ind { get; set; }

    public int? pool_active_ind { get; set; }

    public int? member_active_ind { get; set; }
}
