namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Setting
{
    public Guid SettingId { get; set; }

    public string Name { get; set; } = null!;

    public string Value { get; set; } = null!;

    public Guid? MemberId { get; set; }

    public virtual Member1? Member { get; set; }
}
