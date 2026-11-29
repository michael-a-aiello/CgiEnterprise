using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class CAUT_reason
{
    public Guid CAUT_reason_id { get; set; }

    public string? display_name { get; set; }

    public int? seq { get; set; }

    public int? active_ind { get; set; }
}
