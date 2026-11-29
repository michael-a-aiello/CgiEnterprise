using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class resolution_contact_method
{
    public Guid resolution_contact_method_id { get; set; }

    public string? display_name { get; set; }

    public int? seq { get; set; }

    public int? active_ind { get; set; }

    public virtual ICollection<ticket1> ticket1s { get; set; } = new List<ticket1>();
}
