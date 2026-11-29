using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class pool_member_xref
{
    public Guid? pool_id { get; set; }

    public Guid? member_id { get; set; }

    public int? active_ind { get; set; }

    public virtual member1? member { get; set; }

    public virtual pool? pool { get; set; }
}
