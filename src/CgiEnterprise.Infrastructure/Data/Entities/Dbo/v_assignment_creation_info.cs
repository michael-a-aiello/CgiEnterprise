using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_assignment_creation_info
{
    public Guid project_id { get; set; }

    public Guid ticket_id { get; set; }

    public Guid? PSA_id { get; set; }

    public Guid? activity_id { get; set; }

    public string? ProjectName { get; set; }

    public string? CustomerName { get; set; }

    public string? PSA_activity_code { get; set; }

    public string? BillingAction { get; set; }

    public string PSA_Code { get; set; } = null!;

    public Guid? customer_id { get; set; }
}
