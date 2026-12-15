using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class va_member
{
    public string? member_display_name { get; set; }

    public string? member_first_name { get; set; }

    public string? member_last_name { get; set; }

    public string? member_short_name { get; set; }

    public string? enterprise_id { get; set; }

    public string? member_email { get; set; }

    public string? member_PSA_number { get; set; }

    public string? member_tax_location { get; set; }

    public int? PSA_sync_enabled_ind { get; set; }

    public Guid member_id { get; set; }
}
