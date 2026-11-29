using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class FKModificationLog
{
    public long LogId { get; set; }

    public DateTime RunAt { get; set; }

    public string fk_name { get; set; } = null!;

    public string parent_schema { get; set; } = null!;

    public string parent_table { get; set; } = null!;

    public bool? created_cascade { get; set; }

    public string? note { get; set; }
}
