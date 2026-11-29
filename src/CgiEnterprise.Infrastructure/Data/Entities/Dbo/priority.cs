using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class priority
{
    public Guid priority_id { get; set; }

    public string? display_name { get; set; }

    public string? priority_descr { get; set; }

    public int? seq { get; set; }

    public int? active_ind { get; set; }

    public virtual ICollection<ticket1> ticket1s { get; set; } = new List<ticket1>();
}
