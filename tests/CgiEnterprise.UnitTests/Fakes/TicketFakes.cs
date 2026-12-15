using CgiEnterprise.Application.Tickets;

namespace CgiEnterprise.UnitTests.Fakes;

public sealed class FakeTicketRepository : ITicketRepository
{
    public TicketSearchResult Result { get; set; } = new([], 0, 0, 0, 0);

    public TicketSearchCriteria? LastCriteria { get; private set; }

    public int SearchCalls { get; private set; }

    public Task<TicketSearchResult> SearchAsync(TicketSearchCriteria criteria, CancellationToken cancellationToken)
    {
        SearchCalls++;
        LastCriteria = criteria;
        return Task.FromResult(Result);
    }
}

public sealed class FakeCustomerAssignmentRepository : ICustomerAssignmentRepository
{
    public IReadOnlyList<Guid> AssignedCustomerIds { get; set; } = [];

    public IReadOnlyList<CustomerOption> Options { get; set; } = [];

    public Guid? LastMemberId { get; private set; }

    public IReadOnlyCollection<Guid>? LastOptionIds { get; private set; }

    public Task<IReadOnlyList<Guid>> GetAssignedCustomerIdsAsync(Guid memberId, CancellationToken cancellationToken)
    {
        LastMemberId = memberId;
        return Task.FromResult(AssignedCustomerIds);
    }

    public Task<IReadOnlyList<CustomerOption>> GetCustomerOptionsAsync(
        IReadOnlyCollection<Guid> customerIds,
        CancellationToken cancellationToken)
    {
        LastOptionIds = customerIds;
        return Task.FromResult(Options);
    }
}
