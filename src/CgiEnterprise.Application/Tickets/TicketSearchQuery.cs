namespace CgiEnterprise.Application.Tickets;

/// <summary>What the caller asked for. Customer scoping is applied by the use case, not the caller.</summary>
public sealed record TicketSearchQuery(
    int Page,
    int PageSize,
    string? SortField,
    bool Descending,
    string? SearchTerm,
    TicketTypeFilter TypeFilter,
    Guid? CustomerId);
