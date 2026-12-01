namespace CgiEnterprise.Infrastructure.Data.Entities.Cal;

public class Holiday
{
    public string? DisplayName { get; set; }

    public DateOnly HolidayDate { get; set; }

    public int? ActiveInd { get; set; }
}
