using CgiEnterprise.Application.Tickets;
using CgiEnterprise.Infrastructure.Data.Contexts;
using CgiEnterprise.Infrastructure.Data.Entities.Dbo;
using CgiEnterprise.Infrastructure.Tickets;
using CgiEnterprise.UnitTests.Fakes;

namespace CgiEnterprise.UnitTests.Infrastructure.Tickets;

public class TicketRepositoryTests
{
    private static readonly Guid CustomerA = Guid.NewGuid();
    private static readonly Guid CustomerB = Guid.NewGuid();
    private static readonly Guid AppA = Guid.NewGuid();
    private static readonly Guid AppB = Guid.NewGuid();
    private static readonly Guid DescriptionType = TicketConstants.CommentTypeWorkRequestDescription;
    private static readonly Guid OtherCommentType = Guid.NewGuid();
    private static readonly Guid ChangeTypeId = Guid.NewGuid();

    private static readonly Guid StatusActiveId = TicketConstants.StatusActive;
    private static readonly Guid StatusAssignedId = TicketConstants.StatusAssigned;
    private static readonly Guid StatusAcceptedId = TicketConstants.StatusAccepted;
    private static readonly Guid StatusClosedId = TicketConstants.StatusClosed;
    private static readonly Guid StatusCompletedId = TicketConstants.StatusCompleted;

    private static readonly Guid ActiveTicketId = Guid.NewGuid();
    private static readonly Guid ClosedTicketId = Guid.NewGuid();
    private static readonly Guid OtherCustomerTicketId = Guid.NewGuid();
    private static readonly Guid QaTicketId = Guid.NewGuid();
    private static readonly Guid NullStatusTicketId = Guid.NewGuid();
    private static readonly Guid CompletedTicketId = Guid.NewGuid();

    private static TicketSearchCriteria Criteria(
        TicketTypeFilter filter = TicketTypeFilter.AllTickets,
        string? searchTerm = null,
        string? sortField = null,
        bool descending = false,
        int page = 0,
        int pageSize = 10,
        params Guid[] customerIds) =>
        new(        customerIds.Length == 0 ? new[] { CustomerA } : customerIds, filter, searchTerm, sortField, descending, page, pageSize);

    private static async Task SeedAsync(K2DboContext context)
    {
        context.customers.AddRange(
            new customer { customer_id = CustomerA, display_name = "Customer A" },
            new customer { customer_id = CustomerB, display_name = "Customer B" });
        context.applications.AddRange(
            new application { application_id = AppA, customer_id = CustomerA, display_name = "App A" },
            new application { application_id = AppB, customer_id = CustomerB, display_name = "App B" });
        context.ticket_statuses.AddRange(
            new ticket_status { ticket_status_id = StatusActiveId, display_name = "Active" },
            new ticket_status { ticket_status_id = StatusAssignedId, display_name = "Assigned" },
            new ticket_status { ticket_status_id = StatusAcceptedId, display_name = "Accepted" },
            new ticket_status { ticket_status_id = StatusClosedId, display_name = "Closed" },
            new ticket_status { ticket_status_id = StatusCompletedId, display_name = "Completed" });
        context.ticket_types.Add(new ticket_type { ticket_type_id = ChangeTypeId, display_name = "Change" });
        context.comment_types.AddRange(
            new comment_type { comment_type_id = DescriptionType, display_name = "Work Request Description" },
            new comment_type { comment_type_id = OtherCommentType, display_name = "Comment" });

        context.tickets.AddRange(
            NewTicket(ActiveTicketId, 101, "SNOW-101", "Login broken", StatusActiveId, AppA, qa: false,
                modified: new DateTime(2024, 1, 3)),
            NewTicket(ClosedTicketId, 102, "SNOW-102", "Old issue", StatusClosedId, AppA, qa: false,
                modified: new DateTime(2024, 1, 2)),
            NewTicket(OtherCustomerTicketId, 103, "SNOW-103", "Other customer", StatusAssignedId, AppB, qa: false,
                modified: new DateTime(2024, 1, 5)),
            NewTicket(QaTicketId, 104, "SNOW-104", "Needs QA", StatusAcceptedId, AppA, qa: true,
                modified: new DateTime(2024, 1, 4)),
            NewTicket(NullStatusTicketId, null, null, "Unassigned", null, AppA, qa: false,
                modified: new DateTime(2024, 1, 1)),
            NewTicket(CompletedTicketId, 105, "SNOW-105", "Finished", StatusCompletedId, AppA, qa: false,
                modified: new DateTime(2024, 1, 6)));

        context.comments.AddRange(
            NewComment(ActiveTicketId, DescriptionType, "Description A", new DateTime(2024, 1, 1)),
            NewComment(ActiveTicketId, OtherCommentType, "Older note", new DateTime(2024, 1, 1)),
            NewComment(ActiveTicketId, OtherCommentType, "Newer note", new DateTime(2024, 1, 2)));

        await context.SaveChangesAsync();
    }

    private static ticket NewTicket(
        Guid id,
        int? displayName,
        string? snowId,
        string summary,
        Guid? statusId,
        Guid appId,
        bool qa,
        DateTime modified) => new()
    {
        ticket_id = id,
        ticket_type_id = ChangeTypeId,
        display_name = displayName,
        customer_ticket = snowId,
        short_description = summary,
        ticket_status_id = statusId,
        application_id = appId,
        need_qa_assistance_ind = qa,
        modified_date = modified,
    };

    private static comment NewComment(Guid ticketId, Guid typeId, string text, DateTime modified) => new()
    {
        comment_id = Guid.NewGuid(),
        ticket_id = ticketId,
        comment_type_id = typeId,
        comment_text = text,
        comment_modified = modified,
    };

    private static IEnumerable<int?> DisplayNames(TicketSearchResult result) =>
        result.Items.Select(item => item.TicketDisplayName);

    [Fact]
    public async Task Search_ReturnsOnlyTicketsForScopedCustomers()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult result = await repository.SearchAsync(Criteria(), CancellationToken.None);

        Assert.DoesNotContain((int?)103, DisplayNames(result));
        Assert.Equal(5, result.TotalCount);
    }

    [Fact]
    public async Task Search_ReturnsNothing_WhenCustomerNotInScope()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult result = await repository.SearchAsync(Criteria(customerIds: Guid.NewGuid()), CancellationToken.None);

        Assert.Equal(0, result.TotalCount);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task Search_AllOpenTickets_ExcludesClosedAndNullStatus()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult result = await repository.SearchAsync(
            Criteria(TicketTypeFilter.AllOpenTickets), CancellationToken.None);

        Assert.Equal(new int?[] { 101, 104, 105 }, DisplayNames(result).OrderBy(n => n).ToArray());
    }

    [Fact]
    public async Task Search_NewTickets_ReturnsAssignedAndAccepted()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult result = await repository.SearchAsync(
            Criteria(TicketTypeFilter.NewTickets), CancellationToken.None);

        Assert.Equal(new int?[] { 104 }, DisplayNames(result).ToArray());
    }

    [Fact]
    public async Task Search_CompletedTickets_ReturnsOnlyCompleted()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult result = await repository.SearchAsync(
            Criteria(TicketTypeFilter.CompletedTickets), CancellationToken.None);

        Assert.Equal(new int?[] { 105 }, DisplayNames(result).ToArray());
    }

    [Fact]
    public async Task Search_QaRequests_ReturnsOpenTicketsNeedingQaAssistance()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult result = await repository.SearchAsync(
            Criteria(TicketTypeFilter.QaRequests), CancellationToken.None);

        Assert.Equal(new int?[] { 104 }, DisplayNames(result).ToArray());
    }

    [Fact]
    public async Task Search_MatchesSearchTerm_AgainstSummaryAndCommentText()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult bySummary = await repository.SearchAsync(Criteria(searchTerm: "Login"), CancellationToken.None);
        TicketSearchResult byComment = await repository.SearchAsync(Criteria(searchTerm: "Newer note"), CancellationToken.None);

        Assert.Equal(new int?[] { 101 }, DisplayNames(bySummary).ToArray());
        Assert.Equal(new int?[] { 101 }, DisplayNames(byComment).ToArray());
    }

    [Fact]
    public async Task Search_MatchesDisplayNameNumber()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult result = await repository.SearchAsync(Criteria(searchTerm: "105"), CancellationToken.None);

        Assert.Equal(new int?[] { 105 }, DisplayNames(result).ToArray());
    }

    [Fact]
    public async Task Search_ReturnsCountsOverFullFilteredSet_NotJustThePage()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult result = await repository.SearchAsync(
            Criteria(TicketTypeFilter.AllTickets, page: 0, pageSize: 2), CancellationToken.None);

        Assert.Equal(2, result.Items.Count);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(1, result.ActiveCount);
        Assert.Equal(0, result.AssignedCount);
        Assert.Equal(0, result.OnHoldCount);
    }

    [Fact]
    public async Task Search_ReturnsRequestedPage()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult result = await repository.SearchAsync(
            Criteria(sortField: "ticketDisplayName", descending: true, page: 1, pageSize: 2), CancellationToken.None);

        Assert.Equal(new int?[] { 102, 101 }, DisplayNames(result).ToArray());
    }

    [Fact]
    public async Task Search_SortsByDisplayNameDescending()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult result = await repository.SearchAsync(
            Criteria(sortField: "ticketDisplayName", descending: true, pageSize: 10), CancellationToken.None);

        int?[] nonNull = DisplayNames(result).Where(n => n.HasValue).ToArray();
        Assert.Equal(new int?[] { 105, 104, 102, 101 }, nonNull);
    }

    [Fact]
    public async Task Search_SortsByTicketSummary_Ascending()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult result = await repository.SearchAsync(
            Criteria(sortField: "ticketSummary", pageSize: 10), CancellationToken.None);

        Assert.Equal(
            new[] { "Finished", "Login broken", "Needs QA", "Old issue", "Unassigned" },
            result.Items.Select(i => i.TicketSummary).ToArray());
    }

    [Fact]
    public async Task Search_ProjectsDescriptionCommentAndLookupNames()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult result = await repository.SearchAsync(
            Criteria(searchTerm: "Login"), CancellationToken.None);

        TicketListItem item = Assert.Single(result.Items);
        Assert.Equal(ActiveTicketId, item.TicketId);
        Assert.Equal(101, item.TicketDisplayName);
        Assert.Equal("SNOW-101", item.SnowId);
        Assert.Equal("Change", item.TicketTypeName);
        Assert.Equal("Active", item.StatusName);
        Assert.Equal("App A", item.ApplicationName);
        Assert.Equal("Login broken", item.TicketSummary);
        Assert.Equal("Description A", item.TicketDescription);
        Assert.Equal("Newer note", item.TicketComment);
        Assert.Equal(new DateTime(2024, 1, 3), item.ModifiedDate);
    }

    [Fact]
    public async Task Search_ProjectsNullDisplayNameAndEmptyLookups_WhenMissing()
    {
        using var context = K2DboContextFactory.Create();
        await SeedAsync(context);
        var repository = new TicketRepository(context);

        TicketSearchResult result = await repository.SearchAsync(
            Criteria(searchTerm: "Unassigned"), CancellationToken.None);

        TicketListItem item = Assert.Single(result.Items);
        Assert.Null(item.TicketDisplayName);
        Assert.Equal(string.Empty, item.SnowId);
        Assert.Equal(string.Empty, item.StatusName);
        Assert.Equal(string.Empty, item.TicketDescription);
        Assert.Equal(string.Empty, item.TicketComment);
    }
}
