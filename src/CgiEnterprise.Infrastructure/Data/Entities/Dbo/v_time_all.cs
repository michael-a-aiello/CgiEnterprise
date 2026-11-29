using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_time_all
{
    public string time_type { get; set; } = null!;

    public int? ticket_number { get; set; }

    public string? short_description { get; set; }

    public string? member_display_name { get; set; }

    public DateTime? ts_date { get; set; }

    public int? ts_minutes { get; set; }

    public string? ts_comment { get; set; }

    public string? customer_ticket { get; set; }

    public string? ticket_type { get; set; }

    public string? task_type { get; set; }

    public string? task_description { get; set; }

    public string? customer_application_num { get; set; }

    public string? application { get; set; }

    public string? PSA_project_code { get; set; }

    public string? PSA_activity_code { get; set; }

    public string? billing_action { get; set; }

    public string? PSA_name { get; set; }

    public string? customer_name { get; set; }

    public Guid? ts_entered_by { get; set; }

    public DateTime? ts_entered_date { get; set; }

    public Guid? ts_updated_by { get; set; }

    public DateTime? ts_updated_date { get; set; }

    public Guid time_id { get; set; }

    public Guid? task_id { get; set; }
}
