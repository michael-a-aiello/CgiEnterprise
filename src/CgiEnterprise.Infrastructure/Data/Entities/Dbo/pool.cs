using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class pool
{
    public Guid pool_id { get; set; }

    public string? display_name { get; set; }

    public int? active_ind { get; set; }

    public virtual ICollection<department> departments { get; set; } = new List<department>();
}
