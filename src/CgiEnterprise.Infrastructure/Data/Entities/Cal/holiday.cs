using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Cal;

public partial class holiday
{
    public string? display_name { get; set; }

    public DateOnly holiday_date { get; set; }

    public int? active_ind { get; set; }
}
