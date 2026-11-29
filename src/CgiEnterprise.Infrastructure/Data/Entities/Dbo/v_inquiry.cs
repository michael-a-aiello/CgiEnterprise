using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_inquiry
{
    public string time_type { get; set; } = null!;

    public string? member_display_name { get; set; }

    public DateTime? ts_date { get; set; }

    public int? ts_minutes { get; set; }

    public decimal? ts_hours { get; set; }

    public string? ts_comment { get; set; }

    public string? customer { get; set; }

    public string? PSA_project_code { get; set; }

    public string? PSA_description { get; set; }

    public string? activity_code { get; set; }

    public string? billing_action { get; set; }

    public int? ticket_number { get; set; }

    public string? customer_ticket { get; set; }

    public string? ticket_type { get; set; }

    public string? short_description { get; set; }

    public string? task_type { get; set; }

    public string? task_description { get; set; }

    public int? task_seq { get; set; }

    public string? customer_application_num { get; set; }

    public string? application { get; set; }
}
