using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class PSA_billing_action
{
    public Guid PSA_billing_action_id { get; set; }

    public string? display_name { get; set; }

    public int? seq { get; set; }

    public int? active_ind { get; set; }

    public virtual ICollection<activity1> activity1s { get; set; } = new List<activity1>();
}
