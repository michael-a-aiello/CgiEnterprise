using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_department
{
    public string? department { get; set; }

    public string? customer { get; set; }

    public string? short_name { get; set; }

    public int? seq { get; set; }

    public int? active_ind { get; set; }

    public Guid department_id { get; set; }

    public Guid customer_id { get; set; }
}
