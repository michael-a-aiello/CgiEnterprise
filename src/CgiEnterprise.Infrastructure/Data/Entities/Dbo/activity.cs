using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class activity
{
    public Guid activity_id { get; set; }

    public Guid? PSA_id { get; set; }

    public string? PSA_activity_code { get; set; }

    public Guid? PSA_billing_action_ID { get; set; }

    public string? display_name { get; set; }

    public int? active_ind { get; set; }

    public virtual PSA? PSA { get; set; }

    public virtual PSA_billing_action? PSA_billing_action { get; set; }

    public virtual ICollection<task> tasks { get; set; } = new List<task>();

    public virtual ICollection<ticket> tickets { get; set; } = new List<ticket>();
}
