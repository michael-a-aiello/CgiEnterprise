using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class security_role_member_xref
{
    public Guid? security_role_id { get; set; }

    public Guid? member_id { get; set; }

    public int? active_ind { get; set; }

    public virtual member1? member { get; set; }

    public virtual security_role? security_role { get; set; }
}
