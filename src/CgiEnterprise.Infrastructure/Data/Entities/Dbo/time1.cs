using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class time1
{
    public Guid time_id { get; set; }

    public Guid? task_id { get; set; }

    public DateTime? ts_date { get; set; }

    public int? ts_minutes { get; set; }

    public string? ts_comment { get; set; }

    public Guid? ts_updated_by { get; set; }

    public DateTime? ts_updated_date { get; set; }

    public Guid? ts_entered_by { get; set; }

    public DateTime? ts_entered_date { get; set; }

    public Guid? leave_type_id { get; set; }

    public Guid? member_id { get; set; }

    public Guid? leave_type_id_backup { get; set; }

    public virtual leave_type? leave_type { get; set; }

    public virtual member1? member { get; set; }

    public virtual task1? task { get; set; }

    public virtual member1? ts_entered_byNavigation { get; set; }

    public virtual member1? ts_updated_byNavigation { get; set; }
}
