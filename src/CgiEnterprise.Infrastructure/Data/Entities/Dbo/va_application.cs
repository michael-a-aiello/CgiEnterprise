using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class va_application
{
    public string? application { get; set; }

    public string? application_num { get; set; }

    public string? application_type { get; set; }

    public string? customer { get; set; }

    public int? active_ind { get; set; }

    public Guid application_id { get; set; }

    public Guid application_type_id { get; set; }

    public Guid customer_id { get; set; }
}
