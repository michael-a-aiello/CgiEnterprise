using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class swivel_change_detail
{
    public Guid change_id { get; set; }

    public string? change_type { get; set; }

    public DateTime? created_date { get; set; }

    public DateTime? updated_date { get; set; }

    public virtual ICollection<swivel_update> swivel_updates { get; set; } = new List<swivel_update>();
}
