using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_ticket_dept
{
    public string? member_display_name { get; set; }

    public string? department { get; set; }

    public string? ticket_number { get; set; }

    public DateTime? created_date { get; set; }

    public string? ticket_type { get; set; }

    public string? short_description { get; set; }

    public string? ticket_status { get; set; }

    public string? customer_application_num { get; set; }

    public string? application { get; set; }

    public Guid member_id { get; set; }

    public Guid? department_id { get; set; }

    public Guid ticket_id { get; set; }

    public Guid ticket_type_id { get; set; }

    public Guid ticket_status_id { get; set; }

    public Guid application_id { get; set; }
}
