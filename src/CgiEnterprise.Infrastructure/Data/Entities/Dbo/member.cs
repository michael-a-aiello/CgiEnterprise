using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class member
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

    public virtual ICollection<leave> leaves { get; set; } = new List<leave>();

    public virtual ICollection<setting> settings { get; set; } = new List<setting>();

    public virtual ICollection<task> tasks { get; set; } = new List<task>();

    public virtual ICollection<ticket> ticketclosed_byNavigations { get; set; } = new List<ticket>();

    public virtual ICollection<ticket> ticketmodified_byNavigations { get; set; } = new List<ticket>();

    public virtual ICollection<time> timemembers { get; set; } = new List<time>();

    public virtual ICollection<time> timets_entered_byNavigations { get; set; } = new List<time>();

    public virtual ICollection<time> timets_updated_byNavigations { get; set; } = new List<time>();

    public virtual ICollection<member> delegates { get; set; } = new List<member>();

    public virtual ICollection<member> members { get; set; } = new List<member>();
}
