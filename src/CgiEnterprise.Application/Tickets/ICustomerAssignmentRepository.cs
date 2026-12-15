namespace CgiEnterprise.Application.Tickets;

public interface ICustomerAssignmentRepository
{
    /// <summary>Returns the active customers assigned to the K2 member with the given id.</summary>
    Task<IReadOnlyList<Guid>> GetAssignedCustomerIdsAsync(Guid memberId, CancellationToken cancellationToken);

    /// <summary>Returns display options for the given customers, ordered by name.</summary>
    Task<IReadOnlyList<CustomerOption>> GetCustomerOptionsAsync(
        IReadOnlyCollection<Guid> customerIds,
        CancellationToken cancellationToken);
}

public sealed record CustomerOption(Guid CustomerId, string DisplayName);
