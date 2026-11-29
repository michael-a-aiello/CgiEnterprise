using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_security
{
    public string? member_display_name { get; set; }

    public string? security_role { get; set; }

    public string? permission { get; set; }

    public Guid member_id { get; set; }

    public Guid security_role_id { get; set; }

    public Guid permission_id { get; set; }
}
