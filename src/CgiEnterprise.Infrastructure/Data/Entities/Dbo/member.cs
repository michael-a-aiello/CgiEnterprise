using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class member
{
    public int? Client_ID { get; set; }

    public string? Client_LastName { get; set; }

    public string? Client_FirstName { get; set; }

    public string? Client_UserName { get; set; }

    public string? Client_Userdef1 { get; set; }

    public string? Client_EMail { get; set; }

    public int? Client_Flags { get; set; }

    public Guid? member_id { get; set; }

    public string? member_display_name { get; set; }

    public string? member_first_name { get; set; }

    public string? member_last_name { get; set; }

    public string? member_short_name { get; set; }

    public string? enterprise_id { get; set; }

    public string? member_email { get; set; }

    public string? member_PSA_number { get; set; }

    public string? member_tax_location { get; set; }

    public int? PSA_sync_enabled { get; set; }

    public int? active_ind { get; set; }
}
