using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class va_member_customer_xref
{
    public string? member_display_name { get; set; }

    public string? customer { get; set; }

    public Guid member_id { get; set; }

    public Guid customer_id { get; set; }
}
