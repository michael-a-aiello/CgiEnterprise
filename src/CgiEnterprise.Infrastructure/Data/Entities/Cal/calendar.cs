using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Cal;

public partial class calendar
{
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
