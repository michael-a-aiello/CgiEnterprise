namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Task1
{
    public Guid TaskId { get; set; }

    public Guid? TicketId { get; set; }

    public int? TaskSeq { get; set; }

    public int? TaskMultiSeq { get; set; }

    public Guid? MemberId { get; set; }

    public Guid? TaskTypeId { get; set; }

    public string? TaskDescription { get; set; }

    public Guid? TaskStatusId { get; set; }

    public Guid? ActivityId { get; set; }

    public Guid? ApplicationId { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? CompleteDate { get; set; }

    public DateTime? TaskDueDate { get; set; }

    public virtual Activity1? Activity { get; set; }

    public virtual Application1? Application { get; set; }

    public virtual Member1? Member { get; set; }

    public virtual TaskStatus? TaskStatus { get; set; }

    public virtual TaskType? TaskType { get; set; }

    public virtual Ticket1? Ticket { get; set; }

    public virtual ICollection<Time1> Time1S { get; set; } = new List<Time1>();
}
