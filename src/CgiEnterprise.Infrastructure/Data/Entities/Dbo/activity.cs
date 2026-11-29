using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class activity
{
    public int? Lang_id { get; set; }

    public string? Lang_Text { get; set; }

    public int? Active { get; set; }

    public Guid? activity_id { get; set; }

    public string? PSA_activity_code { get; set; }

    public Guid? PSA_id { get; set; }

    public Guid? PSA_billing_action_id { get; set; }

    public int? active_ind { get; set; }
}
