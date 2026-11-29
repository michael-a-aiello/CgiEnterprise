using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_forecast
{
    public DateOnly? forecast_date { get; set; }

    public float? forecast_hours { get; set; }

    public DateOnly? assignment_start_date { get; set; }

    public DateOnly? assignment_end_date { get; set; }

    public string? project_name { get; set; }

    public string? project_type { get; set; }

    public string? project_status { get; set; }

    public string? member_name { get; set; }

    public string? role { get; set; }

    public string? PSA_activity_code { get; set; }

    public int? active_ind { get; set; }

    public Guid forecast_id { get; set; }

    public Guid assignment_id { get; set; }

    public Guid? project_id { get; set; }

    public Guid? member_id { get; set; }

    public Guid? assignment_role_id { get; set; }

    public Guid? activity_id { get; set; }

    public DateOnly actual_date { get; set; }

    public string? actual_year { get; set; }

    public string? actual_month { get; set; }

    public string? actual_day { get; set; }

    public string? calendar_month { get; set; }

    public string? calendar_month_name { get; set; }

    public string? calendar_month_shortname { get; set; }

    public string? day_of_week_name { get; set; }

    public string? day_of_week_shortname { get; set; }

    public int? work_hours { get; set; }

    public int? work_day_ind { get; set; }

    public int? holiday_ind { get; set; }

    public string? holiday_name { get; set; }

    public string? cgi_year { get; set; }

    public string? cgi_month { get; set; }

    public string? cgi_month_long { get; set; }

    public string? cgi_month_name { get; set; }

    public string? cgi_month_shortname { get; set; }

    public string? cgi_week { get; set; }

    public string? cgi_week_friendly { get; set; }

    public string? city_year { get; set; }

    public string? city_month { get; set; }

    public string? city_month_long { get; set; }

    public string? city_week_friendly { get; set; }
}
