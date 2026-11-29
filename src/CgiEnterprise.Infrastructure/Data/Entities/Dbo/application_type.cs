using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class application_type
{
    public Guid application_type_id { get; set; }

    public string? display_name { get; set; }

    public int? seq { get; set; }

    public int? active_ind { get; set; }

    public virtual ICollection<application1> application1s { get; set; } = new List<application1>();
}
