using System;
using System.Collections.Generic;

namespace CgiEnterprise.Infrastructure.Data.Entities.Dbo;

public partial class task
{
    public int? Task_Call_ID { get; set; }

    public int? C2_Task_ID { get; set; }

    public string? Task_Client_ID { get; set; }

    public string? DriverNavigator { get; set; }

    public int? Task_LST_TASKCAT { get; set; }

    public int? Task_LST_TASKSTAT { get; set; }

    public int? Task_Desc_DD_ID { get; set; }

    public int? Task_Solu_DD_ID { get; set; }

    public int? Task_ivProduct_ID { get; set; }

    public int? Task_LST_TASKUDF { get; set; }

    public DateTime? Task_DateEntered { get; set; }

    public DateTime? Task_DateClosed { get; set; }

    public string? DD_Title { get; set; }

    public Guid? task_id { get; set; }

    public Guid? ticket_id { get; set; }

    public int? task_seq { get; set; }

    public Guid? member_id { get; set; }

    public string? task_description { get; set; }

    public Guid? task_type_id { get; set; }

    public Guid? task_status_id { get; set; }

    public Guid? activity_id { get; set; }

    public Guid? application_id { get; set; }

    public DateTime? start_date { get; set; }

    public DateTime? complete_date { get; set; }
}
