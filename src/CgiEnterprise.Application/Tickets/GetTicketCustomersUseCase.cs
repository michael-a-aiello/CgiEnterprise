namespace CgiEnterprise.Application.Tickets;

/// <summary>Lists the customers the signed-in user may filter tickets by. Fails closed like the search.</summary>
public sealed class GetTicketCustomersUseCase(ICustomerAssignmentRepository assignments)
{
    public async Task<IReadOnlyList<CustomerOption>> ExecuteAsync(string? userId, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(userId, out var memberId))
        {
            return [];
        }

        var assigned = await assignments.GetAssignedCustomerIdsAsync(memberId, cancellationToken);
        if (assigned.Count == 0)
        {
            return [];
        }

        return await assignments.GetCustomerOptionsAsync(assigned, cancellationToken);
    }
}
