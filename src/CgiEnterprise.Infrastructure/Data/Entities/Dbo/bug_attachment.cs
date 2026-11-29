using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class bug_attachment
{
    public Guid attachment_id { get; set; }

    public int bug_report_id { get; set; }

    public string file_name { get; set; } = null!;

    public string stored_file_name { get; set; } = null!;

    public string relative_path { get; set; } = null!;

    public string? content_type { get; set; }

    public long size_bytes { get; set; }

    public DateTime uploaded_at { get; set; }

    public string? uploaded_by { get; set; }

    public virtual bug_report bug_report { get; set; } = null!;
}
