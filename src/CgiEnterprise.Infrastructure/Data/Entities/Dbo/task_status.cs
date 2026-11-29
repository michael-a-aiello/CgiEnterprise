using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class task_status
{
    public Guid task_status_id { get; set; }

    public string? display_name { get; set; }

    public int? seq { get; set; }

    public int? active_ind { get; set; }

    public virtual ICollection<task1> task1s { get; set; } = new List<task1>();
}
