namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VCalMonth
{
    public string? CalendarMonth { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? WorkDays { get; set; }

    public int? WorkHours { get; set; }
}
