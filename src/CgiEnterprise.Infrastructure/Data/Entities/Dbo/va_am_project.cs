using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class va_am_project
{
    public int? k2_number { get; set; }

    public string? project_name { get; set; }

    public string? PSA_activity_code { get; set; }

    public DateOnly? start_date { get; set; }

    public DateOnly? end_date { get; set; }

    public string? project_status { get; set; }

    public string? project_type { get; set; }

    public string? project_manager { get; set; }

    public Guid project_id { get; set; }

    public Guid? project_type_id { get; set; }

    public Guid? ticket_id { get; set; }

    public Guid? activity_id { get; set; }

    public Guid? project_status_id { get; set; }

    public Guid member_id { get; set; }
}
