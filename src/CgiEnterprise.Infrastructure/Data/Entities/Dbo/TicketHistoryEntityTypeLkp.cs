using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class TicketHistoryEntityTypeLkp
{
    public short Id { get; set; }

    public string Code { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public int? SortOrder { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<TicketChangeHistory> TicketChangeHistories { get; set; } = new List<TicketChangeHistory>();

    public virtual ICollection<TicketHistoryChangeTypeLkp> TicketHistoryChangeTypeLkps { get; set; } = new List<TicketHistoryChangeTypeLkp>();
}
