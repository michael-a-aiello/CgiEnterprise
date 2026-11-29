using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class setting
{
    public Guid setting_id { get; set; }

    public string name { get; set; } = null!;

    public string value { get; set; } = null!;

    public Guid? member_id { get; set; }

    public virtual member1? member { get; set; }
}
