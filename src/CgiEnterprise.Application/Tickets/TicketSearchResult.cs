namespace CgiEnterprise.Application.Tickets;

/// <summary>Repository output: one page of items plus counts over the full filtered set.</summary>
public sealed record TicketSearchResult(
    IReadOnlyList<TicketListItem> Items,
    int TotalCount,
    int ActiveCount,
    int AssignedCount,
    int OnHoldCount);
