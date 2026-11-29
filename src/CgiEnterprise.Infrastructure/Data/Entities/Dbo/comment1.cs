using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class comment1
{
    public Guid comment_id { get; set; }

    public Guid? ticket_id { get; set; }

    public Guid? comment_type_id { get; set; }

    public string? comment_text { get; set; }

    public string? created_by { get; set; }

    public string? modified_by { get; set; }

    public DateTime? comment_modified { get; set; }

    public DateTime? comment_created { get; set; }

    public bool _internal { get; set; }

    public Guid? current_version_id { get; set; }

    public DateTime? locked_at { get; set; }

    public string? locked_by { get; set; }

    public virtual comment_type? comment_type { get; set; }

    public virtual ICollection<comment_version> comment_versions { get; set; } = new List<comment_version>();

    public virtual ticket1? ticket { get; set; }
}
