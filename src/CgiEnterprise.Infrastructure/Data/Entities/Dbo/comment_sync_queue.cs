using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class comment_sync_queue
{
    public Guid queue_id { get; set; }

    public Guid comment_version_id { get; set; }

    public string sync_status { get; set; } = null!;

    public DateTime created_at { get; set; }

    public DateTime? processed_at { get; set; }

    public string? external_reference_id { get; set; }

    public virtual comment_version comment_version { get; set; } = null!;
}
