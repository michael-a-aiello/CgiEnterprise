using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_member_department_xref
{
    public string? member { get; set; }

    public string? department { get; set; }

    public Guid member_id { get; set; }

    public Guid department_id { get; set; }

    public int? xref_active_ind { get; set; }

    public int? member_active_ind { get; set; }

    public int? department_active_ind { get; set; }
}
