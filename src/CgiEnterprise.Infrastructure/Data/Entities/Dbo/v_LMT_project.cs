using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_LMT_project
{
    public string? display_name { get; set; }

    public string? LMT_project_name { get; set; }

    public string? PSA_activity_code { get; set; }

    public DateTime? start_date { get; set; }

    public DateTime? end_date { get; set; }

    public string? LMT_status { get; set; }

    public string? project_type { get; set; }

    public int? active_ind { get; set; }

    public Guid LMT_project_id { get; set; }

    public Guid? LMT_project_type_id { get; set; }

    public Guid? ticket_id { get; set; }

    public Guid? activity_id { get; set; }

    public Guid? LMT_status_id { get; set; }
}
