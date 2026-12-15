using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class va_assignment
{
    public int? ticket_number { get; set; }

    public string? project_name { get; set; }

    public string? project_type { get; set; }

    public string? project_status { get; set; }

    public string? member_name { get; set; }

    public string? role { get; set; }

    public string? PSA_activity_code { get; set; }

    public int? active_ind { get; set; }

    public Guid assignment_id { get; set; }

    public Guid? project_id { get; set; }

    public Guid? member_id { get; set; }

    public Guid? assignment_role_id { get; set; }

    public Guid? activity_id { get; set; }
}
