using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_cal_month
{
    public string? calendar_month { get; set; }

    public DateOnly? start_date { get; set; }

    public DateOnly? end_date { get; set; }

    public int? work_days { get; set; }

    public int? work_hours { get; set; }
}
