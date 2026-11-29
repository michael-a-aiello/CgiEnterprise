using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class email_type
{
    public Guid email_type_id { get; set; }

    public string? display_name { get; set; }

    public int? active_ind { get; set; }

    public virtual ICollection<email_preference> email_preferences { get; set; } = new List<email_preference>();
}
