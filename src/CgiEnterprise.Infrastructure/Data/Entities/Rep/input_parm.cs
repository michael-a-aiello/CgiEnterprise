namespace CgiEnterprise.Infrastructure.Data.Entities.Rep;

public class InputParm
{
    public Guid? ReportId { get; set; }

    public Guid? ParmId { get; set; }

    public string? DisplayName { get; set; }

    public string? ParmName { get; set; }

    public string? ParmDatatype { get; set; }

    public int? Seq { get; set; }

    public int? Req { get; set; }

    public virtual Report? Report { get; set; }
}
