using CgiEnterprise.Application.Tickets;
using CgiEnterprise.UnitTests.Fakes;

namespace CgiEnterprise.UnitTests.Application.Tickets;

public class GetTicketCustomersUseCaseTests
{
    private static readonly Guid MemberId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid CustomerA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    private readonly FakeCustomerAssignmentRepository _assignments = new();

    [Fact]
    public async Task ExecuteAsync_ReturnsAssignedCustomerOptions()
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        _assignments.Options = [new CustomerOption(CustomerA, "Acme")];
        var useCase = new GetTicketCustomersUseCase(_assignments);

        IReadOnlyList<CustomerOption> result = await useCase.ExecuteAsync(MemberId.ToString(), CancellationToken.None);

        Assert.Equal(MemberId, _assignments.LastMemberId);
        Assert.Equal([CustomerA], _assignments.LastOptionIds);
        Assert.Equal("Acme", Assert.Single(result).DisplayName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-a-guid")]
    public async Task ExecuteAsync_ReturnsEmpty_WhenUserIdIsMissingOrInvalid(string? userId)
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        var useCase = new GetTicketCustomersUseCase(_assignments);

        IReadOnlyList<CustomerOption> result = await useCase.ExecuteAsync(userId, CancellationToken.None);

        Assert.Empty(result);
        Assert.Null(_assignments.LastMemberId);
        Assert.Null(_assignments.LastOptionIds);
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsEmpty_WhenUserHasNoAssignments()
    {
        _assignments.AssignedCustomerIds = [];
        var useCase = new GetTicketCustomersUseCase(_assignments);

        IReadOnlyList<CustomerOption> result = await useCase.ExecuteAsync(MemberId.ToString(), CancellationToken.None);

        Assert.Empty(result);
        Assert.Null(_assignments.LastOptionIds);
    }
}
