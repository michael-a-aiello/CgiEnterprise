using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class CAUT1
{
    public Guid? CAUT_id { get; set; }

    public Guid? ticket_id { get; set; }

    public DateTime? CAUT_date { get; set; }

    public Guid? CAUT_reason_id { get; set; }

    public string? CAUT_auth_by { get; set; }

    public string? CAUT_comment { get; set; }

    public DateTime? CAUT_granted_date { get; set; }

    public DateOnly? last_modified_date { get; set; }

    public DateOnly? created_date { get; set; }

    public string? last_modified_by { get; set; }

    public string? created_by { get; set; }

    public string? created_by_user_id { get; set; }

    public string? last_modified_by_user_id { get; set; }
}
