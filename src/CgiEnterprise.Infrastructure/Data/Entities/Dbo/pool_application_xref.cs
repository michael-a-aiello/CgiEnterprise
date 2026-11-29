using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class pool_application_xref
{
    public Guid? pool_id { get; set; }

    public Guid? application_id { get; set; }

    public int? active_ind { get; set; }

    public virtual application1? application { get; set; }

    public virtual pool? pool { get; set; }
}
