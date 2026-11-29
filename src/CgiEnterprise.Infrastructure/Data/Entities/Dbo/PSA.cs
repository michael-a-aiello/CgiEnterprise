using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class PSA
{
    public Guid PSA_id { get; set; }

    public string? PSA_project_code { get; set; }

    public string? display_name { get; set; }

    public Guid? customer_id { get; set; }

    public int? active_ind { get; set; }

    public virtual ICollection<activity1> activity1s { get; set; } = new List<activity1>();

    public virtual customer? customer { get; set; }
}
