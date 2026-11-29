using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class tag
{
    public Guid tag_id { get; set; }

    public Guid? ticket_id { get; set; }

    public string? tag1 { get; set; }

    public int? active_ind { get; set; }

    public virtual ticket1? ticket { get; set; }
}
