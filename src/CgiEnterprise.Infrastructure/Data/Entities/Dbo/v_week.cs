namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VWeek
{
    public string? CgiMonth { get; set; }

    public string? CgiWeek { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? WorkDays { get; set; }

    public int? WorkHours { get; set; }
}
