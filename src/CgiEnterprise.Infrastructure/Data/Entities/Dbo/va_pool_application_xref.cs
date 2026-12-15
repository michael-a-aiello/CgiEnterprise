using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class va_pool_application_xref
{
    public string? application { get; set; }

    public string? pool { get; set; }

    public Guid application_id { get; set; }

    public Guid pool_id { get; set; }
}
