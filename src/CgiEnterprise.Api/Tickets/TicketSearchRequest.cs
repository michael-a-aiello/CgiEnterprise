using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CgiEnterprise.Application.Tickets;

namespace CgiEnterprise.Api.Tickets;

/// <summary>Request body for <c>POST api/tickets/search</c>. Bounds are validated before the use case runs.</summary>
public sealed record TicketSearchRequest
{
    [Range(0, int.MaxValue)]
    public int Page { get; init; }

    [Range(1, SearchTicketsUseCase.MaxPageSize)]
    public int PageSize { get; init; } = 10;

    public string? SortField { get; init; }

    [RegularExpression("^(asc|desc)$", ErrorMessage = "SortOrder must be 'asc' or 'desc'.")]
    public string SortOrder { get; init; } = "desc";

    [MaxLength(200)]
    public string? SearchTerm { get; init; }

    [JsonConverter(typeof(JsonStringEnumConverter<TicketTypeFilter>))]
    public TicketTypeFilter TicketTypeFilter { get; init; } = TicketTypeFilter.AllOpenTickets;

    public Guid? CustomerId { get; init; }
}
