using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class bug_report
{
    public int bug_report_id { get; set; }

    public string? title { get; set; }

    public string module { get; set; } = null!;

    public string? description_html { get; set; }

    public string? steps_html { get; set; }

    public string? expected_html { get; set; }

    public string? actual_html { get; set; }

    public byte status { get; set; }

    public byte? severity { get; set; }

    public string? created_by { get; set; }

    public DateTime created_at { get; set; }

    public DateTime? updated_at { get; set; }

    public virtual ICollection<bug_attachment> bug_attachments { get; set; } = new List<bug_attachment>();
}
