namespace CgiEnterprise.Infrastructure.Data.Entities.Cal;

public class Calendar
{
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
