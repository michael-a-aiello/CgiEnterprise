using CgiEnterprise.Application.Tickets;
using CgiEnterprise.Infrastructure.Data.Contexts;
using CgiEnterprise.Infrastructure.Data.Entities.Dbo;
using Microsoft.EntityFrameworkCore;

namespace CgiEnterprise.Infrastructure.Tickets;

/// <summary>Searches K2 tickets with the same filter, search, and sort rules as the legacy TicketService.</summary>
internal sealed class TicketRepository(K2DboContext context) : ITicketRepository
{
    public async Task<TicketSearchResult> SearchAsync(TicketSearchCriteria criteria, CancellationToken cancellationToken)
    {
        var customerIds = criteria.CustomerIds.ToList();

        IQueryable<ticket> scoped = context.tickets.AsNoTracking()
            .Where(t => (t.application != null && t.application.customer_id != null && customerIds.Contains(t.application.customer_id.Value))
                        || (t.activity != null && t.activity.PSA != null && t.activity.PSA.customer_id != null && customerIds.Contains(t.activity.PSA.customer_id.Value)));

        IQueryable<ticket> filtered = ApplyTypeFilter(scoped, criteria.TypeFilter);
        filtered = ApplySearch(filtered, criteria.SearchTerm);

        int totalCount = await filtered.CountAsync(cancellationToken);
        int activeCount = await filtered.CountAsync(t => t.ticket_status_id == TicketConstants.StatusActive, cancellationToken);
        int assignedCount = await filtered.CountAsync(t => t.ticket_status_id == TicketConstants.StatusAssigned, cancellationToken);
        int onHoldCount = await filtered.CountAsync(t => t.ticket_status_id == TicketConstants.StatusOnHold, cancellationToken);

        IQueryable<ticket> sorted = ApplySort(filtered, criteria.SortField, criteria.Descending);

        var pageRows = await sorted
            .Skip(criteria.Page * criteria.PageSize)
            .Take(criteria.PageSize)
            .Select(t => new TicketListItem(
                t.ticket_id,
                t.display_name,
                t.customer_ticket ?? string.Empty,
                (t.ticket_type != null ? t.ticket_type.display_name : null) ?? string.Empty,
                (t.department != null ? t.department.display_name : null) ?? string.Empty,
                (t.application != null ? t.application.display_name : null) ?? string.Empty,
                (t.ticket_status != null ? t.ticket_status.display_name : null) ?? string.Empty,
                t.short_description ?? string.Empty,
                t.comments
                    .Where(c => c.comment_type_id == TicketConstants.CommentTypeWorkRequestDescription)
                    .Select(c => c.comment_text)
                    .FirstOrDefault() ?? string.Empty,
                t.comments
                    .Where(c => c.comment_type_id != TicketConstants.CommentTypeWorkRequestDescription)
                    .OrderByDescending(c => c.comment_modified)
                    .Select(c => c.comment_text)
                    .FirstOrDefault() ?? string.Empty,
                t.modified_date))
            .ToListAsync(cancellationToken);

        return new TicketSearchResult(
            pageRows,
            totalCount,
            activeCount,
            assignedCount,
            onHoldCount);
    }

    private static IQueryable<ticket> ApplyTypeFilter(IQueryable<ticket> query, TicketTypeFilter filter) => filter switch
    {
        TicketTypeFilter.AllOpenTickets => query.Where(t => t.ticket_status_id != null && t.ticket_status_id != TicketConstants.StatusClosed),
        TicketTypeFilter.NewTickets => query.Where(t => t.ticket_status_id == TicketConstants.StatusAssigned || t.ticket_status_id == TicketConstants.StatusAccepted),
        TicketTypeFilter.CompletedTickets => query.Where(t => t.ticket_status_id == TicketConstants.StatusCompleted),
        TicketTypeFilter.QaRequests => query.Where(t => t.ticket_status_id != null && t.ticket_status_id != TicketConstants.StatusClosed && t.need_qa_assistance_ind),
        _ => query,
    };

    private static IQueryable<ticket> ApplySearch(IQueryable<ticket> query, string? searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return query;
        }

        string term = searchTerm;

        return query.Where(t =>
            (t.display_name != null && t.display_name.ToString()!.Contains(term))
            || (t.customer_ticket != null && t.customer_ticket.Contains(term))
            || (t.short_description != null && t.short_description.Contains(term))
            || (t.long_description != null && t.long_description.Contains(term))
            || (t.ticket_type != null && t.ticket_type.display_name != null && t.ticket_type.display_name.Contains(term))
            || (t.project_number != null && t.project_number.Contains(term))
            || (t.SRCA_ticket_number != null && t.SRCA_ticket_number.Contains(term))
            || (t.requestor != null && t.requestor.Contains(term))
            || (t.ticket_status != null && t.ticket_status.display_name != null && t.ticket_status.display_name.Contains(term))
            || (t.resolution_contact_person != null && t.resolution_contact_person.Contains(term))
            || t.comments.Any(c => c.comment_text != null && c.comment_text.Contains(term))
            || (t.department != null && t.department.display_name != null && t.department.display_name.Contains(term))
            || (t.application != null && t.application.display_name != null && t.application.display_name.Contains(term)));
    }

    private static IQueryable<ticket> ApplySort(IQueryable<ticket> query, string? sortField, bool descending)
    {
        IOrderedQueryable<ticket> ordered = sortField?.ToLowerInvariant() switch
        {
            "ticketdisplayname" => descending ? query.OrderByDescending(t => t.display_name) : query.OrderBy(t => t.display_name),
            "snowid" => descending ? query.OrderByDescending(t => t.customer_ticket) : query.OrderBy(t => t.customer_ticket),
            "tickettypename" => descending ? query.OrderByDescending(t => t.ticket_type!.display_name) : query.OrderBy(t => t.ticket_type!.display_name),
            "departmentname" => descending ? query.OrderByDescending(t => t.department!.display_name) : query.OrderBy(t => t.department!.display_name),
            "applicationname" => descending ? query.OrderByDescending(t => t.application!.display_name) : query.OrderBy(t => t.application!.display_name),
            "statusname" => descending ? query.OrderByDescending(t => t.ticket_status!.display_name) : query.OrderBy(t => t.ticket_status!.display_name),
            "modifieddate" => descending ? query.OrderByDescending(t => t.modified_date) : query.OrderBy(t => t.modified_date),
            "ticketsummary" => descending ? query.OrderByDescending(t => t.short_description) : query.OrderBy(t => t.short_description),
            "ticketdescription" => descending
                ? query.OrderByDescending(t => t.comments.Where(c => c.comment_type_id == TicketConstants.CommentTypeWorkRequestDescription).Select(c => c.comment_text).FirstOrDefault())
                : query.OrderBy(t => t.comments.Where(c => c.comment_type_id == TicketConstants.CommentTypeWorkRequestDescription).Select(c => c.comment_text).FirstOrDefault()),
            "ticketcomment" => descending
                ? query.OrderByDescending(t => t.comments.Where(c => c.comment_type_id != TicketConstants.CommentTypeWorkRequestDescription).OrderByDescending(c => c.comment_modified).Select(c => c.comment_text).FirstOrDefault())
                : query.OrderBy(t => t.comments.Where(c => c.comment_type_id != TicketConstants.CommentTypeWorkRequestDescription).OrderByDescending(c => c.comment_modified).Select(c => c.comment_text).FirstOrDefault()),
            _ => query.OrderByDescending(t => t.modified_date),
        };

        return ordered.ThenBy(t => t.ticket_id);
    }
}
