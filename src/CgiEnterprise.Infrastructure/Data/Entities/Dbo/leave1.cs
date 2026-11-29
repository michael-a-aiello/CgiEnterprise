using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class leave1
{
    public Guid leave_id { get; set; }

    public Guid? leave_type_id { get; set; }

    public Guid? member_id { get; set; }

    public virtual leave_type? leave_type { get; set; }

    public virtual member1? member { get; set; }
}
