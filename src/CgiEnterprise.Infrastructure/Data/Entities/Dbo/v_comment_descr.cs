using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_comment_descr
{
    public string? ticket_number { get; set; }

    public DateTime? comment_date { get; set; }

    public string? comment_type { get; set; }

    public Guid? member_id { get; set; }

    public string? comment_text { get; set; }
}
