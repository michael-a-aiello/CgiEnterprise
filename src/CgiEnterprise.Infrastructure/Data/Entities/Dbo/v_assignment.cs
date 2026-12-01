namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class VAssignment
{
    public string? Project { get; set; }

    public string? Member { get; set; }

    public string? Role { get; set; }

    public DateOnly? AssignmentStartDate { get; set; }

    public DateOnly? AssignmentEndDate { get; set; }

    public float? BudgetHours { get; set; }

    public int? ActiveInd { get; set; }

    public int? DefaultAssignmentInd { get; set; }

    public int? DefaultPercentage { get; set; }

    public int? PlannedInd { get; set; }

    public Guid AssignmentId { get; set; }
}
