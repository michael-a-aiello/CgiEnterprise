using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Rep;

public partial class report
{
    public Guid report_id { get; set; }

    public string? display_name { get; set; }

    public string? proc_name { get; set; }

    public int? active_fl { get; set; }

    public int? seq { get; set; }
}
