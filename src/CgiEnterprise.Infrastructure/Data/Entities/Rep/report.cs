namespace CgiEnterprise.Infrastructure.Data.Entities.Rep;

public class Report
{
    public Guid ReportId { get; set; }

    public string? DisplayName { get; set; }

    public string? ProcName { get; set; }

    public int? ActiveFl { get; set; }

    public int? Seq { get; set; }
}
