using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_assignment
{
    public string? project { get; set; }

    public string? member { get; set; }

    public string? role { get; set; }

    public DateOnly? assignment_start_date { get; set; }

    public DateOnly? assignment_end_date { get; set; }

    public float? budget_hours { get; set; }

    public int? active_ind { get; set; }

    public int? default_assignment_ind { get; set; }

    public int? default_percentage { get; set; }

    public int? planned_ind { get; set; }

    public Guid assignment_id { get; set; }
}
