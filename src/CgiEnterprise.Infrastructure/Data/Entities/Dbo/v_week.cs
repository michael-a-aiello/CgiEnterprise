using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_week
{
    public string? cgi_month { get; set; }

    public string? cgi_week { get; set; }

    public DateOnly? start_date { get; set; }

    public DateOnly? end_date { get; set; }

    public int? work_days { get; set; }

    public int? work_hours { get; set; }
}
