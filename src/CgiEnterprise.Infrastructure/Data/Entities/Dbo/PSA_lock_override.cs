using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class PSA_lock_override
{
    public Guid? PSA_ID { get; set; }

    public Guid? member_id { get; set; }

    public DateTime? unlock_start_date { get; set; }

    public DateTime? unlock_end_date { get; set; }

    public int? active_ind { get; set; }

    public virtual PSA? PSA { get; set; }

    public virtual member1? member { get; set; }
}
