using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Rep;

public partial class input_parm
{
    public Guid? report_id { get; set; }

    public Guid? parm_id { get; set; }

    public string? display_name { get; set; }

    public string? parm_name { get; set; }

    public string? parm_datatype { get; set; }

    public int? seq { get; set; }

    public int? req { get; set; }

    public virtual report? report { get; set; }
}
