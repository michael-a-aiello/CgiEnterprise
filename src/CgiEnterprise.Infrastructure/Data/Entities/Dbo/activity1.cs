namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Activity1
{
    public Guid ActivityId { get; set; }

    public Guid? PsaId { get; set; }

    public string? PsaActivityCode { get; set; }

    public Guid? PsaBillingActionId { get; set; }

    public string? DisplayName { get; set; }

    public int? ActiveInd { get; set; }

    public virtual Psa? Psa { get; set; }

    public virtual PsaBillingAction? PsaBillingAction { get; set; }

    public virtual ICollection<Task1> Task1S { get; set; } = new List<Task1>();

    public virtual ICollection<Ticket1> Ticket1S { get; set; } = new List<Ticket1>();
}
