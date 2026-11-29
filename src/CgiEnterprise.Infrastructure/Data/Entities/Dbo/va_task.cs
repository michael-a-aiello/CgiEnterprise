using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class va_task
{
    public string? ticket_number { get; set; }

    public string? ticket_description { get; set; }

    public string? ticket_status { get; set; }

    public int? task_seq { get; set; }

    public string? member_display_name { get; set; }

    public string? task_description { get; set; }

    public string? task_type { get; set; }

    public string? task_status { get; set; }

    public string? PSA_activity_code { get; set; }

    public string? application { get; set; }

    public string? customer_application_num { get; set; }

    public Guid ticket_id { get; set; }

    public Guid ticket_status_id { get; set; }

    public Guid task_id { get; set; }

    public Guid task_type_id { get; set; }

    public Guid task_status_id { get; set; }

    public Guid activity_id { get; set; }

    public Guid application_id { get; set; }
}
