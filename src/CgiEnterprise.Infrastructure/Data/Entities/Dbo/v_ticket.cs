using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class v_ticket
{
    public string? display_name { get; set; }

    public string? priority { get; set; }

    public string? short_description { get; set; }

    public string? customer_ticket { get; set; }

    public string? ticket_type { get; set; }

    public string? department { get; set; }

    public string? status { get; set; }

    public string? hold_reason { get; set; }

    public string? customer_application_num { get; set; }

    public string? application { get; set; }

    public Guid? project_status_id { get; set; }

    public int? LMT_enable_ind { get; set; }

    public string? project_number { get; set; }

    public string? SRCA_ticket_number { get; set; }

    public int? PMO_managed_ind { get; set; }

    public int? estimated_hours { get; set; }

    public int? requirements_met_score { get; set; }

    public DateTime? project_start_date { get; set; }

    public DateTime? project_end_date { get; set; }

    public DateTime? scheduled_UAT_start_date { get; set; }

    public DateTime? scheduled_deployment_date { get; set; }

    public string? requestor { get; set; }

    public DateTime? resolved_date { get; set; }

    public string? resolution_contact_person { get; set; }

    public DateTime? resolution_contact_date { get; set; }

    public string? resolution_contact_method { get; set; }

    public DateTime? created_date { get; set; }

    public DateTime? closed_date { get; set; }

    public string? closed_by_name { get; set; }

    public DateTime? modified_date { get; set; }

    public string? modified_by_name { get; set; }

    public DateTime? required_date { get; set; }

    public DateTime? carb_due_date { get; set; }

    public DateTime? implementation_date { get; set; }

    public DateTime? proposal_delivery_date { get; set; }

    public string? customer { get; set; }

    public string? PSA_code { get; set; }

    public string? activity_code { get; set; }

    public Guid ticket_id { get; set; }

    public Guid? ticket_type_id { get; set; }

    public Guid? priority_id { get; set; }

    public Guid? department_id { get; set; }

    public Guid? ticket_status_id { get; set; }

    public Guid? application_id { get; set; }

    public Guid? hold_reason_id { get; set; }

    public Guid? closed_by { get; set; }

    public Guid? modified_by { get; set; }

    public Guid? activity_id { get; set; }

    public Guid? resolution_contact_method_id { get; set; }
}
