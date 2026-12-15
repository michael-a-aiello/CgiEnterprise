using CgiEnterprise.Application.Tickets;
using CgiEnterprise.Infrastructure.Data.Entities.Dbo;
using CgiEnterprise.Infrastructure.Tickets;
using CgiEnterprise.UnitTests.Fakes;

namespace CgiEnterprise.UnitTests.Infrastructure.Tickets;

public class CustomerAssignmentRepositoryTests
{
    private static readonly Guid MemberId = Guid.NewGuid();
    private static readonly Guid OtherMemberId = Guid.NewGuid();
    private static readonly Guid CustomerA = Guid.NewGuid();
    private static readonly Guid CustomerB = Guid.NewGuid();
    private static readonly Guid CustomerC = Guid.NewGuid();

    [Fact]
    public async Task GetAssignedCustomerIds_ReturnsOnlyActiveAssignmentsForMember()
    {
        using var context = K2DboContextFactory.Create();
        context.member_customer_xrefs.AddRange(
            new member_customer_xref { member_id = MemberId, customer_id = CustomerA, active_ind = 1 },
            new member_customer_xref { member_id = MemberId, customer_id = CustomerB, active_ind = 0 },
            new member_customer_xref { member_id = OtherMemberId, customer_id = CustomerC, active_ind = 1 });
        await context.SaveChangesAsync();

        var repository = new CustomerAssignmentRepository(context);

        IReadOnlyList<Guid> ids = await repository.GetAssignedCustomerIdsAsync(MemberId, CancellationToken.None);

        Assert.Equal([CustomerA], ids);
    }

    [Fact]
    public async Task GetAssignedCustomerIds_ReturnsDistinctCustomers_WhenDuplicateAssignmentsExist()
    {
        using var context = K2DboContextFactory.Create();
        context.member_customer_xrefs.AddRange(
            new member_customer_xref { member_id = MemberId, customer_id = CustomerA, active_ind = 1 },
            new member_customer_xref { member_id = MemberId, customer_id = CustomerA, active_ind = 1 });
        await context.SaveChangesAsync();

        var repository = new CustomerAssignmentRepository(context);

        IReadOnlyList<Guid> ids = await repository.GetAssignedCustomerIdsAsync(MemberId, CancellationToken.None);

        Assert.Equal([CustomerA], ids);
    }

    [Fact]
    public async Task GetAssignedCustomerIds_ReturnsEmpty_WhenMemberHasNoAssignments()
    {
        using var context = K2DboContextFactory.Create();
        var repository = new CustomerAssignmentRepository(context);

        IReadOnlyList<Guid> ids = await repository.GetAssignedCustomerIdsAsync(MemberId, CancellationToken.None);

        Assert.Empty(ids);
    }

    [Fact]
    public async Task GetCustomerOptions_ReturnsRequestedCustomersOrderedByName()
    {
        using var context = K2DboContextFactory.Create();
        context.customers.AddRange(
            new customer { customer_id = CustomerA, display_name = "Zeta Health" },
            new customer { customer_id = CustomerB, display_name = "Alpha Bank" },
            new customer { customer_id = CustomerC, display_name = "Not Requested" });
        await context.SaveChangesAsync();

        var repository = new CustomerAssignmentRepository(context);

        IReadOnlyList<CustomerOption> options = await repository.GetCustomerOptionsAsync([CustomerA, CustomerB], CancellationToken.None);

        Assert.Collection(
            options,
            first =>
            {
                Assert.Equal(CustomerB, first.CustomerId);
                Assert.Equal("Alpha Bank", first.DisplayName);
            },
            second =>
            {
                Assert.Equal(CustomerA, second.CustomerId);
                Assert.Equal("Zeta Health", second.DisplayName);
            });
    }

    [Fact]
    public async Task GetCustomerOptions_UsesEmptyName_WhenDisplayNameIsNull()
    {
        using var context = K2DboContextFactory.Create();
        context.customers.Add(new customer { customer_id = CustomerA, display_name = null });
        await context.SaveChangesAsync();

        var repository = new CustomerAssignmentRepository(context);

        IReadOnlyList<CustomerOption> options = await repository.GetCustomerOptionsAsync([CustomerA], CancellationToken.None);

        Assert.Equal(string.Empty, Assert.Single(options).DisplayName);
    }

    [Fact]
    public async Task GetCustomerOptions_ReturnsEmpty_WhenNoIdsRequested()
    {
        using var context = K2DboContextFactory.Create();
        var repository = new CustomerAssignmentRepository(context);

        IReadOnlyList<CustomerOption> options = await repository.GetCustomerOptionsAsync([], CancellationToken.None);

        Assert.Empty(options);
    }
}
