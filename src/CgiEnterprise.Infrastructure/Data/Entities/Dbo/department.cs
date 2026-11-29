using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class department
{
    public Guid department_id { get; set; }

    public Guid? customer_id { get; set; }

    public string? display_name { get; set; }

    public string? short_name { get; set; }

    public int? seq { get; set; }

    public int? active_ind { get; set; }

    public Guid? pool_id { get; set; }

    public virtual customer? customer { get; set; }

    public virtual pool? pool { get; set; }

    public virtual ICollection<ticket1> ticket1s { get; set; } = new List<ticket1>();
}
