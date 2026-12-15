namespace CgiEnterprise.Application.Tickets;

public interface ITicketRepository
{
    Task<TicketSearchResult> SearchAsync(TicketSearchCriteria criteria, CancellationToken cancellationToken);
}
