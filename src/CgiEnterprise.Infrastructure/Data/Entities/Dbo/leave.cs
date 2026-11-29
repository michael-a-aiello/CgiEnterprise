using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class leave
{
    public DateTime? TSH_Date { get; set; }

    public string? TSH_Client_ID { get; set; }

    public int? TSD_LST_TSTYPE { get; set; }

    public string? Lang_ItemDataText { get; set; }

    public string? TSD_Comment { get; set; }

    public DateTime? TSD_DateEntered { get; set; }

    public string? TSD_EnteredBy { get; set; }

    public DateTime? TSD_DateMod { get; set; }

    public string? TSD_LastModifBy { get; set; }

    public float? TSD_NbrMin { get; set; }

    public Guid? leave_type_id { get; set; }

    public string? leave_display_name { get; set; }

    public Guid? time_id { get; set; }

    public Guid? leave_id { get; set; }

    public DateTime? ts_date { get; set; }

    public int? ts_minutes { get; set; }

    public string? ts_comment { get; set; }

    public Guid? ts_entered_by { get; set; }

    public DateTime? ts_entered_date { get; set; }

    public Guid? ts_updated_by { get; set; }

    public DateTime? ts_updated_date { get; set; }

    public Guid? member_id { get; set; }

    public string? member_display_name { get; set; }

    public string? display_name { get; set; }

    public string? TRC_code { get; set; }

    public virtual member1? member { get; set; }

    public virtual member1? ts_entered_byNavigation { get; set; }

    public virtual member1? ts_updated_byNavigation { get; set; }
}
