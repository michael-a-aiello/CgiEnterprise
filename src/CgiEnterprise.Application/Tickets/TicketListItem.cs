namespace CgiEnterprise.Application.Tickets;

public sealed record TicketListItem(
    Guid TicketId,
    int? TicketDisplayName,
    string SnowId,
    string TicketTypeName,
    string DepartmentName,
    string ApplicationName,
    string StatusName,
    string TicketSummary,
    string TicketDescription,
    string TicketComment,
    DateTime? ModifiedDate);
