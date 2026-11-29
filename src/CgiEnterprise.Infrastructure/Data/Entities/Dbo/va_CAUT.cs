using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class va_CAUT
{
    public string? ticket { get; set; }

    public string? ticket_status { get; set; }

    public string? CAUT_reason { get; set; }

    public DateTime? CAUT_date { get; set; }

    public string? CAUT_auth_by { get; set; }

    public string? CAUT_comment { get; set; }

    public Guid ticket_id { get; set; }

    public Guid CAUT_reason_id { get; set; }
}
