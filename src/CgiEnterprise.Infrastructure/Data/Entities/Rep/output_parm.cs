namespace CgiEnterprise.Infrastructure.Data.Entities.Rep;

public class OutputParm
{
    public Guid? ReportId { get; set; }

    public Guid? ParmId { get; set; }

    public string? DisplayName { get; set; }

    public string? ParmName { get; set; }

    public string? ParmDatatype { get; set; }

    public int? Seq { get; set; }

    public virtual Report? Report { get; set; }
}
