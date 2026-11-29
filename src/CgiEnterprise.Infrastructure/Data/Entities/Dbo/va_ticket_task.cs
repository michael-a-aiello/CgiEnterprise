using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class va_ticket_task
{
    public string? member_display_name { get; set; }

    public string? task_description { get; set; }

    public string? ticket_number { get; set; }

    public string? short_description { get; set; }

    public string? ticket_status { get; set; }

    public string? customer { get; set; }

    public string? PSA_project_code { get; set; }

    public string? PSA_activity_code { get; set; }

    public string? billing_action { get; set; }

    public Guid member_id { get; set; }

    public Guid task_id { get; set; }

    public Guid ticket_id { get; set; }

    public Guid customer_id { get; set; }

    public Guid PSA_ID { get; set; }

    public Guid activity_id { get; set; }

    public Guid PSA_billing_action_id { get; set; }
}
