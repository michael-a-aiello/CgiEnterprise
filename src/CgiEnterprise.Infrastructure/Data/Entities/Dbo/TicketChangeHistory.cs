using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class TicketChangeHistory
{
    public Guid TicketChangeHistoryId { get; set; }

    public Guid TicketId { get; set; }

    public short EntityTypeId { get; set; }

    public short ChangeTypeId { get; set; }

    public Guid? RelatedEntityId { get; set; }

    public string? FieldName { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public Guid? ChangedById { get; set; }

    public string? ChangedByDisplayName { get; set; }

    public DateTimeOffset ChangedAt { get; set; }

    public int? TicketDisplayNumber { get; set; }

    public string? ExternalRef { get; set; }

    public string? Message { get; set; }

    public bool ActiveInd { get; set; }

    public virtual TicketHistoryChangeTypeLkp ChangeType { get; set; } = null!;

    public virtual TicketHistoryEntityTypeLkp EntityType { get; set; } = null!;

    public virtual ticket1 Ticket { get; set; } = null!;
}
