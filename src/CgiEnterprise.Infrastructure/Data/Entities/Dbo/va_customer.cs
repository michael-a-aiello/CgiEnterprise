using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class va_customer
{
    public string? customer { get; set; }

    public Guid customer_id { get; set; }
}
