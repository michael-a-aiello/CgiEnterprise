using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class member1
{
    public Guid member_id { get; set; }

    public string? member_display_name { get; set; }

    public string? member_first_name { get; set; }

    public string? member_last_name { get; set; }

    public string? member_short_name { get; set; }

    public string? enterprise_id { get; set; }

    public string? member_email { get; set; }

    public string? member_PSA_number { get; set; }

    public string? member_tax_location { get; set; }

    public int? PSA_sync_enabled_ind { get; set; }

    public int? active_ind { get; set; }

    public DateOnly? timesheet_lock_override_date { get; set; }

    public virtual ICollection<email_preference> email_preferences { get; set; } = new List<email_preference>();

    public virtual ICollection<leave1> leave1s { get; set; } = new List<leave1>();

    public virtual ICollection<setting> settings { get; set; } = new List<setting>();

    public virtual ICollection<task1> task1s { get; set; } = new List<task1>();

    public virtual ICollection<ticket1> ticket1closed_byNavigations { get; set; } = new List<ticket1>();

    public virtual ICollection<ticket1> ticket1modified_byNavigations { get; set; } = new List<ticket1>();

    public virtual ICollection<time1> time1members { get; set; } = new List<time1>();

    public virtual ICollection<time1> time1ts_entered_byNavigations { get; set; } = new List<time1>();

    public virtual ICollection<time1> time1ts_updated_byNavigations { get; set; } = new List<time1>();

    public virtual ICollection<member1> delegates { get; set; } = new List<member1>();

    public virtual ICollection<member1> members { get; set; } = new List<member1>();
}
