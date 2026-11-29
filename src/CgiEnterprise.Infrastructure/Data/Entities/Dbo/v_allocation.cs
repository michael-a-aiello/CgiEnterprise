using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_allocation
{
    public DateTime? allocation_start_date { get; set; }

    public DateTime? allocation_end_date { get; set; }

    public int? allocation_work_days { get; set; }

    public int? allocation_hours { get; set; }

    public float? allocation_percent { get; set; }

    public string? project_name { get; set; }

    public string? project_type { get; set; }

    public string? LMT_project_status { get; set; }

    public string? member_name { get; set; }

    public string? role { get; set; }

    public string? PSA_activity_code { get; set; }

    public int? active_ind { get; set; }

    public string? ticket_number { get; set; }

    public string? ticket_description { get; set; }

    public Guid allocation_id { get; set; }

    public Guid assignment_id { get; set; }

    public Guid? LMT_project_id { get; set; }

    public Guid? member_id { get; set; }

    public Guid? assignment_role_id { get; set; }

    public Guid? activity_id { get; set; }

    public Guid ticket_id { get; set; }
}
