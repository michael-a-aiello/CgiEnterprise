namespace CgiEnterprise.Application.Tickets;

/// <summary>
/// Searches tickets for the signed-in user. Results are limited to the customers the user is assigned to.
/// Fails closed: an unknown user id or no assignments returns an empty page.
/// </summary>
public sealed class SearchTicketsUseCase(
    ITicketRepository tickets,
    ICustomerAssignmentRepository assignments)
{
    public const int MaxPageSize = 100;

    // Sort fields the grid may request. Anything else falls back to the repository default order.
    private static readonly HashSet<string> SortFields = new(StringComparer.OrdinalIgnoreCase)
    {
        "ticketDisplayName",
        "snowId",
        "ticketTypeName",
        "departmentName",
        "applicationName",
        "statusName",
        "modifiedDate",
        "ticketSummary",
        "ticketDescription",
        "ticketComment",
    };

    public async Task<TicketSearchPage> ExecuteAsync(
        string? userId,
        TicketSearchQuery query,
        CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(query.Page);
        ArgumentOutOfRangeException.ThrowIfLessThan(query.PageSize, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(query.PageSize, MaxPageSize);

        var customerIds = await ResolveCustomerScopeAsync(userId, query.CustomerId, cancellationToken);
        if (customerIds.Count == 0)
        {
            return new TicketSearchPage([], 0, query.Page, query.PageSize, 0, 0, 0, 0, 0);
        }

        var criteria = new TicketSearchCriteria(
            customerIds,
            query.TypeFilter,
            NormalizeSearchTerm(query.SearchTerm),
            ResolveSortField(query.SortField),
            query.Descending,
            query.Page,
            query.PageSize);

        var result = await tickets.SearchAsync(criteria, cancellationToken);

        return new TicketSearchPage(
            result.Items,
            result.TotalCount,
            query.Page,
            query.PageSize,
            CalculateTotalPages(result.TotalCount, query.PageSize),
            result.ActiveCount,
            result.AssignedCount,
            result.OnHoldCount,
            result.ActiveCount + result.AssignedCount + result.OnHoldCount);
    }

    /// <summary>
    /// Returns the customers the user may see. A requested customer narrows the scope only when the user is assigned to it.
    /// </summary>
    private async Task<IReadOnlyList<Guid>> ResolveCustomerScopeAsync(
        string? userId,
        Guid? requestedCustomerId,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(userId, out var memberId))
        {
            return [];
        }

        var assigned = await assignments.GetAssignedCustomerIdsAsync(memberId, cancellationToken);
        if (requestedCustomerId is null)
        {
            return assigned;
        }

        return assigned.Contains(requestedCustomerId.Value) ? [requestedCustomerId.Value] : [];
    }

    private static string? NormalizeSearchTerm(string? searchTerm)
    {
        var trimmed = searchTerm?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }

    private static string? ResolveSortField(string? sortField)
    {
        if (string.IsNullOrWhiteSpace(sortField))
        {
            return null;
        }

        return SortFields.TryGetValue(sortField, out var canonical) ? canonical : null;
    }

    private static int CalculateTotalPages(int totalCount, int pageSize) =>
        (totalCount + pageSize - 1) / pageSize;
}
