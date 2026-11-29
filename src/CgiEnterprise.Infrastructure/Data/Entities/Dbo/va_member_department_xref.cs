using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class va_member_department_xref
{
    public string? member { get; set; }

    public string? department { get; set; }

    public Guid member_id { get; set; }

    public Guid department_id { get; set; }
}
