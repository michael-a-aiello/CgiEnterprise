namespace CgiEnterprise.Application.Tickets;

/// <summary>Use case output: a page of tickets with paging and summary totals.</summary>
public sealed record TicketSearchPage(
    IReadOnlyList<TicketListItem> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages,
    int ActiveCount,
    int AssignedCount,
    int OnHoldCount,
    int TotalOpenCount);
