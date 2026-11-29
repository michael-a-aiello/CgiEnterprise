using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class ticket1
{
    public Guid ticket_id { get; set; }

    public int? display_name { get; set; }

    public Guid? priority_id { get; set; }

    public string? short_description { get; set; }

    public string? long_description { get; set; }

    public string? customer_ticket { get; set; }

    public Guid? ticket_type_id { get; set; }

    public Guid? department_id { get; set; }

    public Guid? ticket_status_id { get; set; }

    public Guid? hold_reason_id { get; set; }

    public Guid? activity_id { get; set; }

    public Guid? application_id { get; set; }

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

    public Guid? resolution_contact_method_id { get; set; }

    public DateTime? created_date { get; set; }

    public DateTime? closed_date { get; set; }

    public Guid? closed_by { get; set; }

    public DateTime? modified_date { get; set; }

    public Guid? modified_by { get; set; }

    public DateTime? required_date { get; set; }

    public DateTime? carb_due_date { get; set; }

    public DateTime? implementation_date { get; set; }

    public DateTime? proposal_delivery_date { get; set; }

    public Guid? requirements_met_id { get; set; }

    public bool no_response_ind { get; set; }

    public DateTime? DueDate { get; set; }

    public bool need_qa_assistance_ind { get; set; }

    public virtual ICollection<TicketChangeHistory> TicketChangeHistories { get; set; } = new List<TicketChangeHistory>();

    public virtual activity1? activity { get; set; }

    public virtual application1? application { get; set; }

    public virtual member1? closed_byNavigation { get; set; }

    public virtual ICollection<comment1> comment1s { get; set; } = new List<comment1>();

    public virtual department? department { get; set; }

    public virtual hold_reason? hold_reason { get; set; }

    public virtual member1? modified_byNavigation { get; set; }

    public virtual priority? priority { get; set; }

    public virtual project_status1? project_status { get; set; }

    public virtual requirements_met_score? requirements_met { get; set; }

    public virtual resolution_contact_method? resolution_contact_method { get; set; }

    public virtual ICollection<swivel_update> swivel_updates { get; set; } = new List<swivel_update>();

    public virtual ICollection<tag> tags { get; set; } = new List<tag>();

    public virtual ICollection<task1> task1s { get; set; } = new List<task1>();

    public virtual ticket_status? ticket_status { get; set; }

    public virtual ticket_type? ticket_type { get; set; }
}
