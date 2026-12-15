using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v2_time
{
    public string? c2_num { get; set; }

    public string? ticket_desc { get; set; }

    public int? task_seq { get; set; }

    public string? task_type { get; set; }

    public string? member_display_name { get; set; }

    public decimal? ts_hours { get; set; }

    public string? PSA_activity_code { get; set; }

    public int? TSD_TSH_ID { get; set; }

    public int? TSD_Seq { get; set; }

    public int? TSD_Call_ID { get; set; }

    public int? TSD_Task_ID { get; set; }

    public string? TSD_PROJECT_ID { get; set; }

    public string? TSD_ACTIVITY_ID { get; set; }

    public string? TSD_BILLING_ACTION { get; set; }

    public int? TSD_EMPLID { get; set; }

    public int? TSD_NbrMin { get; set; }

    public DateTime? TSH_Date { get; set; }

    public string? TSH_Client_ID { get; set; }

    public Guid? member_id { get; set; }

    public Guid? ticket_id { get; set; }

    public Guid? time_id { get; set; }

    public Guid? task_id { get; set; }

    public DateTime? ts_date { get; set; }

    public int? ts_minutes { get; set; }

    public string? ts_comment { get; set; }

    public Guid? ts_updated_by { get; set; }

    public DateTime? ts_updated_date { get; set; }
}
