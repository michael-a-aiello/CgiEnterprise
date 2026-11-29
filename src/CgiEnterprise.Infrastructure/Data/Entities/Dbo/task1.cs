using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class task1
{
    public Guid task_id { get; set; }

    public Guid? ticket_id { get; set; }

    public int? task_seq { get; set; }

    public int? task_multi_seq { get; set; }

    public Guid? member_id { get; set; }

    public Guid? task_type_id { get; set; }

    public string? task_description { get; set; }

    public Guid? task_status_id { get; set; }

    public Guid? activity_id { get; set; }

    public Guid? application_id { get; set; }

    public DateTime? start_date { get; set; }

    public DateTime? complete_date { get; set; }

    public DateTime? task_due_date { get; set; }

    public virtual activity1? activity { get; set; }

    public virtual application1? application { get; set; }

    public virtual member1? member { get; set; }

    public virtual task_status? task_status { get; set; }

    public virtual task_type? task_type { get; set; }

    public virtual ticket1? ticket { get; set; }

    public virtual ICollection<time1> time1s { get; set; } = new List<time1>();
}
