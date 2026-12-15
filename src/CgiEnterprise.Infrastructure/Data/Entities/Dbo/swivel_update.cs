using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class swivel_update
{
    public Guid swivel_id { get; set; }

    public Guid ticket_id { get; set; }

    public int? ticket_number { get; set; }

    public string? snow_id { get; set; }

    public string? user_id { get; set; }

    public string? user_name { get; set; }

    public string? sender_id { get; set; }

    public DateTime? created_date { get; set; }

    public string? change_detail { get; set; }

    public Guid? change_id { get; set; }

    public string? change_data { get; set; }

    public bool active_ind { get; set; }

    public DateTime? updated_date { get; set; }

    public string? updated_by_user { get; set; }

    public string? caut_comment { get; set; }

    public string? created_by_user { get; set; }

    public string? AuthorizedBy { get; set; }

    public DateTime? NewAuthorizedDate { get; set; }

    public DateTime? OriginalAuthorizedDate { get; set; }

    public string? caut_reason { get; set; }

    public Guid? comment_id { get; set; }

    public virtual swivel_change_detail? change { get; set; }

    public virtual comment? comment { get; set; }

    public virtual AspNetUser? sender { get; set; }

    public virtual ticket ticket { get; set; } = null!;
}
