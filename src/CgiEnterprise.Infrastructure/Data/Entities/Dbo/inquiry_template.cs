using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class inquiry_template
{
    public Guid inquiry_template_id { get; set; }

    public string name { get; set; } = null!;

    public string query_payload { get; set; } = null!;

    public string? created_by_user_id { get; set; }

    public DateTime created_at_utc { get; set; }

    public string? updated_by_user_id { get; set; }

    public DateTime? updated_at_utc { get; set; }

    public bool is_deleted { get; set; }
}
