using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class member_department_xref
{
    public Guid? member_id { get; set; }

    public Guid? department_id { get; set; }

    public int? active_ind { get; set; }

    public virtual department? department { get; set; }

    public virtual member1? member { get; set; }
}
