using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_LMT_eligible_ticket
{
    public string? display_name { get; set; }

    public string? short_description { get; set; }

    public string? PSA_activity_code { get; set; }

    public DateTime? project_start_date { get; set; }

    public DateTime? project_end_date { get; set; }

    public Guid ticket_id { get; set; }

    public Guid activity_id { get; set; }
}
