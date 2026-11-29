using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class email_preference
{
    public Guid pref_id { get; set; }

    public Guid? member_id { get; set; }

    public Guid? email_type_id { get; set; }

    public int? active_ind { get; set; }

    public virtual email_type? email_type { get; set; }

    public virtual member1? member { get; set; }
}
