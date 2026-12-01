namespace CgiEnterprise.Infrastructure.Data.Entities.Cal;

public class Month
{
    public string DisplayName { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? ActiveInd { get; set; }
}
