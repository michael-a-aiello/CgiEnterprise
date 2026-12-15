using CgiEnterprise.Api.Tickets;
using CgiEnterprise.Application.Auth;
using CgiEnterprise.Application.Tickets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CgiEnterprise.Api.Controllers;

/// <summary>
/// Serves the K2 ticket list and the customer filter for signed-in users with the <c>User</c> role.
/// </summary>
/// <remarks>
/// Customer scope always comes from the caller's K2 member assignments. Clients cannot widen it.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "User")]
public class TicketsController(
    SearchTicketsUseCase searchTickets,
    GetTicketCustomersUseCase getCustomers,
    ICurrentUser currentUser) : ControllerBase
{
    /// <summary>Returns one page of tickets for the caller's assigned customers, with summary counts.</summary>
    /// <param name="request">Paging, sorting, search, type filter, and optional customer filter.</param>
    /// <param name="cancellationToken">Cancels the search when the client disconnects.</param>
    /// <return>A page of ticket rows and summary counts. Returns 400 for invalid paging or sort values.</return>
    [HttpPost("search")]
    public async Task<ActionResult<TicketSearchPage>> Search([FromBody] TicketSearchRequest request, CancellationToken cancellationToken)
    {
        var query = new TicketSearchQuery(
            request.Page,
            request.PageSize,
            request.SortField,
            string.Equals(request.SortOrder, "desc", StringComparison.OrdinalIgnoreCase),
            request.SearchTerm,
            request.TicketTypeFilter,
            request.CustomerId);

        TicketSearchPage page = await searchTickets.ExecuteAsync(currentUser.UserId, query, cancellationToken);

        return Ok(page);
    }

    /// <summary>Returns the customers the caller is assigned to, for the customer filter.</summary>
    /// <param name="cancellationToken">Cancels the lookup when the client disconnects.</param>
    /// <return>Customer options ordered by name. Empty when the caller has no assignments.</return>
    [HttpGet("customers")]
    public async Task<ActionResult<IReadOnlyList<CustomerOption>>> GetCustomers(CancellationToken cancellationToken)
    {
        IReadOnlyList<CustomerOption> customers = await getCustomers.ExecuteAsync(currentUser.UserId, cancellationToken);

        return Ok(customers);
    }
}
