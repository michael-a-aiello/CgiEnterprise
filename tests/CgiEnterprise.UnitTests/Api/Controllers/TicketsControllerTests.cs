using CgiEnterprise.Api.Controllers;
using CgiEnterprise.Api.Tickets;
using CgiEnterprise.Application.Tickets;
using CgiEnterprise.UnitTests.Fakes;
using Microsoft.AspNetCore.Mvc;

namespace CgiEnterprise.UnitTests.Api.Controllers;

public class TicketsControllerTests
{
    private static readonly Guid MemberId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid CustomerA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

    private readonly FakeTicketRepository _tickets = new();
    private readonly FakeCustomerAssignmentRepository _assignments = new();
    private readonly FakeCurrentUser _currentUser = new() { IsAuthenticated = true, UserId = MemberId.ToString() };

    private TicketsController CreateController() => new(
        new SearchTicketsUseCase(_tickets, _assignments),
        new GetTicketCustomersUseCase(_assignments),
        _currentUser);

    [Fact]
    public async Task Search_MapsRequestToQueryAndReturnsPage()
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        _tickets.Result = new([], 4, 1, 2, 3);
        var controller = CreateController();
        var request = new TicketSearchRequest
        {
            Page = 1,
            PageSize = 2,
            SortField = "modifiedDate",
            SortOrder = "asc",
            SearchTerm = "  pump ",
            TicketTypeFilter = TicketTypeFilter.NewTickets,
            CustomerId = CustomerA,
        };

        ActionResult<TicketSearchPage> response = await controller.Search(request, CancellationToken.None);

        TicketSearchPage page = Assert.IsType<TicketSearchPage>(Assert.IsType<OkObjectResult>(response.Result).Value);
        Assert.Equal(4, page.TotalCount);
        Assert.Equal(2, page.TotalPages);
        Assert.Equal(6, page.TotalOpenCount);

        TicketSearchCriteria criteria = _tickets.LastCriteria!;
        Assert.Equal([CustomerA], criteria.CustomerIds);
        Assert.Equal(TicketTypeFilter.NewTickets, criteria.TypeFilter);
        Assert.Equal("pump", criteria.SearchTerm);
        Assert.Equal("modifiedDate", criteria.SortField);
        Assert.False(criteria.Descending);
        Assert.Equal(1, criteria.Page);
        Assert.Equal(2, criteria.PageSize);
    }

    [Fact]
    public async Task Search_TreatsSortOrderDescCaseInsensitivelyAsDescending()
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        var controller = CreateController();

        await controller.Search(new TicketSearchRequest { SortOrder = "asc" }, CancellationToken.None);
        Assert.False(_tickets.LastCriteria!.Descending);

        await controller.Search(new TicketSearchRequest { SortOrder = "DESC" }, CancellationToken.None);
        Assert.True(_tickets.LastCriteria!.Descending);
    }

    [Fact]
    public async Task Search_ReturnsEmptyPage_WhenCallerHasNoAssignments()
    {
        _assignments.AssignedCustomerIds = [];
        var controller = CreateController();

        ActionResult<TicketSearchPage> response = await controller.Search(new TicketSearchRequest(), CancellationToken.None);

        TicketSearchPage page = Assert.IsType<TicketSearchPage>(Assert.IsType<OkObjectResult>(response.Result).Value);
        Assert.Empty(page.Items);
        Assert.Equal(0, _tickets.SearchCalls);
    }

    [Fact]
    public async Task GetCustomers_ReturnsCustomerOptionsForCaller()
    {
        _assignments.AssignedCustomerIds = [CustomerA];
        _assignments.Options = [new CustomerOption(CustomerA, "Acme")];
        var controller = CreateController();

        ActionResult<IReadOnlyList<CustomerOption>> response = await controller.GetCustomers(CancellationToken.None);

        IReadOnlyList<CustomerOption> options = Assert.IsAssignableFrom<IReadOnlyList<CustomerOption>>(Assert.IsType<OkObjectResult>(response.Result).Value);
        Assert.Equal("Acme", Assert.Single(options).DisplayName);
        Assert.Equal(MemberId, _assignments.LastMemberId);
    }

    [Fact]
    public async Task GetCustomers_ReturnsEmpty_WhenCallerIdIsMissing()
    {
        _currentUser.UserId = null;
        var controller = CreateController();

        ActionResult<IReadOnlyList<CustomerOption>> response = await controller.GetCustomers(CancellationToken.None);

        IReadOnlyList<CustomerOption> options = Assert.IsAssignableFrom<IReadOnlyList<CustomerOption>>(Assert.IsType<OkObjectResult>(response.Result).Value);
        Assert.Empty(options);
    }
}
