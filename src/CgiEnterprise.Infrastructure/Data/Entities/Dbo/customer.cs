using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class customer
{
    public Guid customer_id { get; set; }

    public string? display_name { get; set; }

    public int? active_ind { get; set; }

    public virtual ICollection<PSA> PSAs { get; set; } = new List<PSA>();

    public virtual ICollection<application1> application1s { get; set; } = new List<application1>();

    public virtual ICollection<department> departments { get; set; } = new List<department>();
}
