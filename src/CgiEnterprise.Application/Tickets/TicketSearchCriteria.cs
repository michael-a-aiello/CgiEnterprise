namespace CgiEnterprise.Application.Tickets;

/// <summary>Validated, scoped criteria passed to the repository. CustomerIds is never empty when this is built.</summary>
public sealed record TicketSearchCriteria(
    IReadOnlyCollection<Guid> CustomerIds,
    TicketTypeFilter TypeFilter,
    string? SearchTerm,
    string? SortField,
    bool Descending,
    int Page,
    int PageSize);
