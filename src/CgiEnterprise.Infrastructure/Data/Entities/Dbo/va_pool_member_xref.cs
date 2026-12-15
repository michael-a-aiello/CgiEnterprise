using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class va_pool_member_xref
{
    public string? pool { get; set; }

    public string? member { get; set; }

    public Guid pool_id { get; set; }

    public Guid member_id { get; set; }
}
