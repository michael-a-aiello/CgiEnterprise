using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class project_status
{
    public Guid project_status_id { get; set; }

    public string? display_name { get; set; }

    public int? seq { get; set; }

    public int? active_ind { get; set; }

    public virtual ICollection<ticket> tickets { get; set; } = new List<ticket>();
}
