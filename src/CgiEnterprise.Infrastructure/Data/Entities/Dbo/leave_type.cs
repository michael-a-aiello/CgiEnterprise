using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class leave_type
{
    public Guid leave_type_id { get; set; }

    public string? display_name { get; set; }

    public string? TRC_code { get; set; }

    public virtual ICollection<leave1> leave1s { get; set; } = new List<leave1>();

    public virtual ICollection<time1> time1s { get; set; } = new List<time1>();
}
