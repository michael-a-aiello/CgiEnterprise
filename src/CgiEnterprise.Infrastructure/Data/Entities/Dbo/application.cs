using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class application
{
    public Guid application_id { get; set; }

    public Guid? application_type_id { get; set; }

    public Guid? customer_id { get; set; }

    public string? customer_application_num { get; set; }

    public string? display_name { get; set; }

    public int? active_ind { get; set; }

    public int? first_year_maintenance_ind { get; set; }

    public virtual application_type? application_type { get; set; }

    public virtual customer? customer { get; set; }

    public virtual ICollection<task> tasks { get; set; } = new List<task>();

    public virtual ICollection<ticket> tickets { get; set; } = new List<ticket>();
}
