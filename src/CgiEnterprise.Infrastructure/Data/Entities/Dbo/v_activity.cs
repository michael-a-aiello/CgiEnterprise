using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_activity
{
    public string? customer { get; set; }

    public string? PSA_name { get; set; }

    public string? PSA_code { get; set; }

    public string? PSA_activity_code { get; set; }

    public string? PSA_billing_action { get; set; }

    public int? active_ind { get; set; }

    public Guid activity_id { get; set; }

    public Guid PSA_id { get; set; }

    public Guid PSA_billing_action_id { get; set; }

    public Guid customer_id { get; set; }
}
