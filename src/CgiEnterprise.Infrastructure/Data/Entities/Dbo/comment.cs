using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class comment
{
    public int? Call_ID { get; set; }

    public string? Source_field { get; set; }

    public int? text_length { get; set; }

    public Guid? comment_id { get; set; }

    public Guid? ticket_id { get; set; }

    public Guid? comment_type_id { get; set; }

    public DateTime? comment_time { get; set; }

    public int? comment_seq { get; set; }

    public Guid? comment_member_id { get; set; }

    public string? comment_text { get; set; }
}
