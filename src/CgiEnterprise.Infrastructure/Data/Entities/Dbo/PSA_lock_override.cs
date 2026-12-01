namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class PsaLockOverride
{
    public Guid? PsaId { get; set; }

    public Guid? MemberId { get; set; }

    public DateTime? UnlockStartDate { get; set; }

    public DateTime? UnlockEndDate { get; set; }

    public int? ActiveInd { get; set; }

    public virtual Psa? Psa { get; set; }

    public virtual Member1? Member { get; set; }
}
