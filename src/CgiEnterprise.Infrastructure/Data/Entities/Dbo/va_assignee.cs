using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class va_assignee
{
    public string? ticket_number { get; set; }

    public Guid ticket_id { get; set; }

    public string? assignees { get; set; }
}
