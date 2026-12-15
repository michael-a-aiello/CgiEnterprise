using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class security_role_permission_xref
{
    public Guid? security_role_id { get; set; }

    public Guid? permission_id { get; set; }

    public int? active_ind { get; set; }

    public virtual permission? permission { get; set; }

    public virtual security_role? security_role { get; set; }
}
