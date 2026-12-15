using CgiEnterprise.Application.Tickets;
using CgiEnterprise.UnitTests.Fakes;

namespace CgiEnterprise.UnitTests.Application.Tickets;

public class SearchTicketsUseCaseTests
{
    private static readonly Guid MemberId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid CustomerA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid CustomerB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    private static readonly Guid CustomerOther = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

    private readonly FakeTicketRepository _tickets = new();
    private readonly FakeCustomerAssignmentRepository _assignments = new();

    private SearchTicketsUseCase CreateUseCase() => new(_tickets, _assignments);

    private static TicketSearchQuery Query(
        int page = 0,
        int pageSize = 10,
        string? sortField = null,
        bool descending = true,
        string? searchTerm = null,
        TicketTypeFilter typeFilter = TicketTypeFilter.AllOpenTickets,
        Guid? customerId = null) =>
        new(page, pageSize, sortField, descending, searchTerm, typeFilter, customerId);

    private static TicketListItem Item(int displayName) => new(
        Guid.NewGuid(), displayName, "SNOW-1", "Type", "Dept", "App", "Active",
        "Summary", "Description", "Comment", DateTime.UtcNow);

    [Fact]
    public async Task ExecuteAsync_ScopesToAllAssignedCustomers_WhenNoCustomerRequested()
    {
        _assignments.AssignedCustomerIds = [CustomerA, CustomerB];
        var useCase = CreateUseCase();

        await useCase.ExecuteAsync(MemberId.ToString(), Query(), CancellationToken.None);

        Assert.Equal(MemberId, _assignments.LastMemberId);
        Assert.NotNull(_tickets.LastCriteria);
        Assert.Equal([CustomerA, CustomerB], _tickets.LastCriteria!.CustomerIds);
    }

    [Fact]
    public async Task ExecuteAsync_NarrowsToRequestedCustomer_WhenAssigned()
    {
        _assignments.AssignedCustomerIds = [CustomerA, CustomerB];
        var useCase = CreateUseCase();

        await useCase.ExecuteAsync(MemberId.ToString(), Query(customerId: CustomerB), CancellationToken.None);

        Assert.Equal([CustomerB], _tickets.LastCriteria!.CustomerIds);
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsEmptyWithoutSearching_WhenRequestedCustomerNotAssigned()
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        _tickets.Result = new([Item(1)], 1, 1, 0, 0);
        var useCase = CreateUseCase();

        TicketSearchPage page = await useCase.ExecuteAsync(MemberId.ToString(), Query(customerId: CustomerOther), CancellationToken.None);

        Assert.Equal(0, _tickets.SearchCalls);
        Assert.Empty(page.Items);
        Assert.Equal(0, page.TotalCount);
        Assert.Equal(0, page.TotalPages);
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsEmptyWithoutSearching_WhenUserIdIsNotAGuid()
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        var useCase = CreateUseCase();

        TicketSearchPage page = await useCase.ExecuteAsync("not-a-guid", Query(), CancellationToken.None);

        Assert.Equal(0, _tickets.SearchCalls);
        Assert.Null(_assignments.LastMemberId);
        Assert.Empty(page.Items);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task ExecuteAsync_ReturnsEmptyWithoutSearching_WhenUserIdIsMissing(string? userId)
    {
        var useCase = CreateUseCase();

        TicketSearchPage page = await useCase.ExecuteAsync(userId, Query(), CancellationToken.None);

        Assert.Equal(0, _tickets.SearchCalls);
        Assert.Empty(page.Items);
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsEmptyWithoutSearching_WhenUserHasNoAssignments()
    {
        _assignments.AssignedCustomerIds = [];
        var useCase = CreateUseCase();

        TicketSearchPage page = await useCase.ExecuteAsync(MemberId.ToString(), Query(), CancellationToken.None);

        Assert.Equal(0, _tickets.SearchCalls);
        Assert.Empty(page.Items);
        Assert.Equal(0, page.TotalOpenCount);
    }

    [Fact]
    public async Task ExecuteAsync_Throws_WhenPageIsNegative()
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        var useCase = CreateUseCase();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            useCase.ExecuteAsync(MemberId.ToString(), Query(page: -1), CancellationToken.None));
        Assert.Equal(0, _tickets.SearchCalls);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task ExecuteAsync_Throws_WhenPageSizeOutOfRange(int pageSize)
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        var useCase = CreateUseCase();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            useCase.ExecuteAsync(MemberId.ToString(), Query(pageSize: pageSize), CancellationToken.None));
    }

    [Theory]
    [InlineData(0, 10, 0)]
    [InlineData(1, 10, 1)]
    [InlineData(10, 10, 1)]
    [InlineData(11, 10, 2)]
    [InlineData(25, 10, 3)]
    public async Task ExecuteAsync_ComputesTotalPages(int totalCount, int pageSize, int expectedPages)
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        _tickets.Result = new([], totalCount, 0, 0, 0);
        var useCase = CreateUseCase();

        TicketSearchPage page = await useCase.ExecuteAsync(MemberId.ToString(), Query(pageSize: pageSize), CancellationToken.None);

        Assert.Equal(expectedPages, page.TotalPages);
        Assert.Equal(totalCount, page.TotalCount);
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsSummaryCountsAndTotalOpen()
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        _tickets.Result = new([Item(1)], 9, 3, 4, 2);
        var useCase = CreateUseCase();

        TicketSearchPage page = await useCase.ExecuteAsync(MemberId.ToString(), Query(page: 2, pageSize: 5), CancellationToken.None);

        Assert.Equal(3, page.ActiveCount);
        Assert.Equal(4, page.AssignedCount);
        Assert.Equal(2, page.OnHoldCount);
        Assert.Equal(9, page.TotalOpenCount);
        Assert.Equal(2, page.Page);
        Assert.Equal(5, page.PageSize);
        Assert.Single(page.Items);
    }

    [Theory]
    [InlineData("ticketDisplayName", "ticketDisplayName")]
    [InlineData("TICKETDISPLAYNAME", "ticketDisplayName")]
    [InlineData("snowId", "snowId")]
    [InlineData("ticketComment", "ticketComment")]
    public async Task ExecuteAsync_PassesAllowlistedSortField_CaseInsensitively(string requested, string expected)
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        var useCase = CreateUseCase();

        await useCase.ExecuteAsync(MemberId.ToString(), Query(sortField: requested), CancellationToken.None);

        Assert.Equal(expected, _tickets.LastCriteria!.SortField);
    }

    [Theory]
    [InlineData("DROP TABLE tickets")]
    [InlineData("unknownField")]
    [InlineData("   ")]
    public async Task ExecuteAsync_DropsUnknownSortField(string requested)
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        var useCase = CreateUseCase();

        await useCase.ExecuteAsync(MemberId.ToString(), Query(sortField: requested), CancellationToken.None);

        Assert.Null(_tickets.LastCriteria!.SortField);
    }

    [Fact]
    public async Task ExecuteAsync_DropsNullSortField()
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        var useCase = CreateUseCase();

        await useCase.ExecuteAsync(MemberId.ToString(), Query(sortField: null), CancellationToken.None);

        Assert.Null(_tickets.LastCriteria!.SortField);
    }

    [Theory]
    [InlineData("  rebar  ", "rebar")]
    [InlineData("   ", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public async Task ExecuteAsync_TrimsSearchTermAndTreatsBlankAsNull(string? requested, string? expected)
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        var useCase = CreateUseCase();

        await useCase.ExecuteAsync(MemberId.ToString(), Query(searchTerm: requested), CancellationToken.None);

        Assert.Equal(expected, _tickets.LastCriteria!.SearchTerm);
    }

    [Fact]
    public async Task ExecuteAsync_ForwardsTypeFilterPagingAndSortDirection()
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        var useCase = CreateUseCase();

        await useCase.ExecuteAsync(
            MemberId.ToString(),
            Query(page: 3, pageSize: 25, descending: false, typeFilter: TicketTypeFilter.QaRequests),
            CancellationToken.None);

        TicketSearchCriteria criteria = _tickets.LastCriteria!;
        Assert.Equal(TicketTypeFilter.QaRequests, criteria.TypeFilter);
        Assert.Equal(3, criteria.Page);
        Assert.Equal(25, criteria.PageSize);
        Assert.False(criteria.Descending);
    }
}
