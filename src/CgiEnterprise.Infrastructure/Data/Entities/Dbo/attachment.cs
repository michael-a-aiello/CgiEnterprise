using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class attachment
{
    public Guid attachment_id { get; set; }

    public Guid ticket_id { get; set; }

    public string file_name { get; set; } = null!;

    public long size { get; set; }

    public string file_type { get; set; } = null!;

    public DateTime date_uploaded { get; set; }

    public string uploaded_by { get; set; } = null!;
}
