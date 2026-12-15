using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class permission
{
    public Guid permission_id { get; set; }

    public string? display_name { get; set; }

    public int? seq { get; set; }

    public int? active_ind { get; set; }
}
