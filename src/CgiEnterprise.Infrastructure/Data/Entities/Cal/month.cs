using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Cal;

public partial class month
{
    public string display_name { get; set; } = null!;

    public DateOnly start_date { get; set; }

    public DateOnly? end_date { get; set; }

    public int? active_ind { get; set; }
}
