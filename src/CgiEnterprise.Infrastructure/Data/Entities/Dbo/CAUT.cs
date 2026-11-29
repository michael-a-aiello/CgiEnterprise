using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class CAUT
{
    public int? CUD_CALL_ID { get; set; }

    public int? CUD_EXTENDED_TF_REASON { get; set; }

    public DateTime? CUD_AGREED_UPON_TIMEFRAME { get; set; }

    public Guid? CAUT_id { get; set; }

    public Guid? ticket_id { get; set; }

    public DateTime? CAUT_date { get; set; }

    public Guid? CAUT_reason_id { get; set; }

    public string? CAUT_comment { get; set; }

    public string? CAUT_auth_by { get; set; }
}
