namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Application
{
    public int? IvProdDataProductId { get; set; }

    public int? IvProdDataTypeId { get; set; }

    public string? IvProdDataText { get; set; }

    public int? UnderscoreLoc { get; set; }

    public Guid? ApplicationId { get; set; }

    public string? CustomerApplicationNumber { get; set; }

    public Guid? ApplicationTypeId { get; set; }

    public Guid? CustomerId { get; set; }

    public string? DisplayName { get; set; }

    public int? ActiveInd { get; set; }
}
