using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class leave_type
{
    public Guid leave_type_id { get; set; }

    public string? display_name { get; set; }

    public string? TRC_code { get; set; }

    public virtual ICollection<leave> leaves { get; set; } = new List<leave>();

    public virtual ICollection<time> times { get; set; } = new List<time>();
}
