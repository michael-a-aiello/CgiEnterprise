using CgiEnterprise.Application.Tickets;
using CgiEnterprise.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CgiEnterprise.Infrastructure.Tickets;

/// <summary>Reads customer assignments from the K2 <c>member_customer_xref</c> table.</summary>
internal sealed class CustomerAssignmentRepository(K2DboContext context) : ICustomerAssignmentRepository
{
    private const int ActiveIndicator = 1;

    public async Task<IReadOnlyList<Guid>> GetAssignedCustomerIdsAsync(Guid memberId, CancellationToken cancellationToken)
    {
        return await context.member_customer_xrefs
            .AsNoTracking()
            .Where(x => x.member_id == memberId && x.active_ind == ActiveIndicator && x.customer_id != null)
            .Select(x => x.customer_id!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CustomerOption>> GetCustomerOptionsAsync(
        IReadOnlyCollection<Guid> customerIds,
        CancellationToken cancellationToken)
    {
        var ids = customerIds.ToList();

        return await context.customers
            .AsNoTracking()
            .Where(c => ids.Contains(c.customer_id))
            .OrderBy(c => c.display_name)
            .Select(c => new CustomerOption(c.customer_id, c.display_name ?? string.Empty))
            .ToListAsync(cancellationToken);
    }
}
