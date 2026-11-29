using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_pool_application_xref
{
    public string? application { get; set; }

    public string? pool { get; set; }

    public Guid application_id { get; set; }

    public Guid pool_id { get; set; }

    public int? xref_active_ind { get; set; }

    public int? application_active_ind { get; set; }

    public int? pool_active_ind { get; set; }
}
