using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class comment_version
{
    public Guid comment_version_id { get; set; }

    public Guid comment_id { get; set; }

    public int version_number { get; set; }

    public string? comment_text { get; set; }

    public string? created_by { get; set; }

    public DateTime created_at { get; set; }

    public string? edit_reason { get; set; }

    public bool is_deleted { get; set; }

    public virtual comment1 comment { get; set; } = null!;

    public virtual comment_sync_queue? comment_sync_queue { get; set; }
}
