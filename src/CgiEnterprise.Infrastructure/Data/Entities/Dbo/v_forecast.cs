namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VForecast
{
    public DateOnly? ForecastDate { get; set; }

    public float? ForecastHours { get; set; }

    public DateOnly? AssignmentStartDate { get; set; }

    public DateOnly? AssignmentEndDate { get; set; }

    public string? ProjectName { get; set; }

    public string? ProjectType { get; set; }

    public string? ProjectStatus { get; set; }

    public string? MemberName { get; set; }

    public string? Role { get; set; }

    public string? PsaActivityCode { get; set; }

    public int? ActiveInd { get; set; }

    public Guid ForecastId { get; set; }

    public Guid AssignmentId { get; set; }

    public Guid? ProjectId { get; set; }

    public Guid? MemberId { get; set; }

    public Guid? AssignmentRoleId { get; set; }

    public Guid? ActivityId { get; set; }

    public DateOnly ActualDate { get; set; }

    public string? ActualYear { get; set; }

    public string? ActualMonth { get; set; }

    public string? ActualDay { get; set; }

    public string? CalendarMonth { get; set; }

    public string? CalendarMonthName { get; set; }

    public string? CalendarMonthShortname { get; set; }

    public string? DayOfWeekName { get; set; }

    public string? DayOfWeekShortname { get; set; }

    public int? WorkHours { get; set; }

    public int? WorkDayInd { get; set; }

    public int? HolidayInd { get; set; }

    public string? HolidayName { get; set; }

    public string? CgiYear { get; set; }

    public string? CgiMonth { get; set; }

    public string? CgiMonthLong { get; set; }

    public string? CgiMonthName { get; set; }

    public string? CgiMonthShortname { get; set; }

    public string? CgiWeek { get; set; }

    public string? CgiWeekFriendly { get; set; }

    public string? CityYear { get; set; }

    public string? CityMonth { get; set; }

    public string? CityMonthLong { get; set; }

    public string? CityWeekFriendly { get; set; }
}
