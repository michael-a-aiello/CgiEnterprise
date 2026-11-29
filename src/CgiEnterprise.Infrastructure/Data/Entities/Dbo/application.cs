using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class application
{
    public int? ivProdData_ProductID { get; set; }

    public int? ivProdData_TypeID { get; set; }

    public string? ivProdData_Text { get; set; }

    public int? underscore_loc { get; set; }

    public Guid? application_id { get; set; }

    public string? customer_application_number { get; set; }

    public Guid? application_type_id { get; set; }

    public Guid? customer_id { get; set; }

    public string? display_name { get; set; }

    public int? active_ind { get; set; }
}
