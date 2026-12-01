namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public class Task
{
    public int? TaskCallId { get; set; }

    public int? C2TaskId { get; set; }

    public string? TaskClientId { get; set; }

    public string? DriverNavigator { get; set; }

    public int? TaskLstTaskcat { get; set; }

    public int? TaskLstTaskstat { get; set; }

    public int? TaskDescDdId { get; set; }

    public int? TaskSoluDdId { get; set; }

    public int? TaskIvProductId { get; set; }

    public int? TaskLstTaskudf { get; set; }

    public DateTime? TaskDateEntered { get; set; }

    public DateTime? TaskDateClosed { get; set; }

    public string? DdTitle { get; set; }

    public Guid? TaskId { get; set; }

    public Guid? TicketId { get; set; }

    public int? TaskSeq { get; set; }

    public Guid? MemberId { get; set; }

    public string? TaskDescription { get; set; }

    public Guid? TaskTypeId { get; set; }

    public Guid? TaskStatusId { get; set; }

    public Guid? ActivityId { get; set; }

    public Guid? ApplicationId { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? CompleteDate { get; set; }
}
