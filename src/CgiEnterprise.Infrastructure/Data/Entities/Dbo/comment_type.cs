using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class comment_type
{
    public Guid comment_type_id { get; set; }

    public string? display_name { get; set; }

    public int? seq { get; set; }

    public int? active_ind { get; set; }

    public virtual ICollection<comment1> comment1s { get; set; } = new List<comment1>();
}
