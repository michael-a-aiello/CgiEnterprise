using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class ticket
{
    public int? Call_ID { get; set; }

    public int? Call_LST_CALLPRIO { get; set; }

    public string? Call_Summary { get; set; }

    public string? CUD_ENPOINT_CASE_NUMBER { get; set; }

    public int? Call_LST_CALLCAT { get; set; }

    public int? Call_Client_ID { get; set; }

    public int? Call_LST_QUEUE { get; set; }

    public int? Call_LST_CALLSTAT { get; set; }

    public int? Call_ivProduct_ID { get; set; }

    public string? CUD_INTERNAL_REFERENCE { get; set; }

    public string? Call_Userdef6 { get; set; }

    public int? CUD_PMO_MANAGED { get; set; }

    public decimal? CUD_ESTIMATED_COST { get; set; }

    public int? CUD_REQUIREMENTS_MET_SCORE { get; set; }

    public DateTime? Call_DateScheduled { get; set; }

    public DateTime? Call_DatePromise { get; set; }

    public DateTime? CUD_NON_CRIT_SCHED1 { get; set; }

    public DateTime? CUD_NON_CRIT_SCHED2 { get; set; }

    public string? Call_Userdef3 { get; set; }

    public string? CUD_RESOLUTION_NAME { get; set; }

    public DateTime? CUD_RESOLUTION_DATE { get; set; }

    public int? CUD_RESOLUTION_METHOD { get; set; }

    public int? CUD_RESOLUTION_NO_RESPONSE { get; set; }

    public DateTime? CUD_COMPLETED_DATE { get; set; }

    public DateTime? CUD_ACCEPT_DATE { get; set; }

    public DateTime? CUD_DISPATCHED_DATE { get; set; }

    public DateTime? Call_DateCompleted { get; set; }

    public int? Call_ClosedBy { get; set; }

    public DateTime? CUD_DATE_REQUIRED { get; set; }

    public DateTime? CUD_CAB_DUE_DATE { get; set; }

    public DateTime? CUD_IMPLEMENTATION_DATE { get; set; }

    public DateTime? CUD_PROPOSALDELIVERERYDATE { get; set; }

    public DateTime? Call_DateMod { get; set; }

    public int? Call_LastModifBy { get; set; }

    public DateTime? Call_DateEntered { get; set; }

    public int? CUD_MANDATE { get; set; }

    public int? CUD_ACTIVITY { get; set; }

    public int? CUD_BILLABLE { get; set; }

    public Guid? ticket_id { get; set; }

    public string? display_name { get; set; }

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
}
