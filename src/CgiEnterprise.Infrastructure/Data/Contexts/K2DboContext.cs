using System;
using System.Collections.Generic;
using CgiEnterprise.Infrastructure.Data.Entities.Dbo;
using Microsoft.EntityFrameworkCore;

namespace CgiEnterprise.Infrastructure.Data.Contexts;

public partial class K2DboContext : DbContext
{
    public K2DboContext(DbContextOptions<K2DboContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

    public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    public virtual DbSet<AspNetUserRole> AspNetUserRoles { get; set; }

    public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

    public virtual DbSet<CAUT> CAUTs { get; set; }

    public virtual DbSet<CAUT1> CAUTs1 { get; set; }

    public virtual DbSet<CAUT_reason> CAUT_reasons { get; set; }

    public virtual DbSet<ClaimCatalog> ClaimCatalogs { get; set; }

    public virtual DbSet<FKModificationLog> FKModificationLogs { get; set; }

    public virtual DbSet<PSA> PSAs { get; set; }

    public virtual DbSet<PSA_billing_action> PSA_billing_actions { get; set; }

    public virtual DbSet<PSA_lock_override> PSA_lock_overrides { get; set; }

    public virtual DbSet<TicketChangeHistory> TicketChangeHistories { get; set; }

    public virtual DbSet<TicketHistoryChangeTypeLkp> TicketHistoryChangeTypeLkps { get; set; }

    public virtual DbSet<TicketHistoryEntityTypeLkp> TicketHistoryEntityTypeLkps { get; set; }

    public virtual DbSet<activity> activities { get; set; }

    public virtual DbSet<activity1> activities1 { get; set; }

    public virtual DbSet<application> applications { get; set; }

    public virtual DbSet<application1> applications1 { get; set; }

    public virtual DbSet<application_type> application_types { get; set; }

    public virtual DbSet<attachment> attachments { get; set; }

    public virtual DbSet<bug_attachment> bug_attachments { get; set; }

    public virtual DbSet<bug_report> bug_reports { get; set; }

    public virtual DbSet<comment> comments { get; set; }

    public virtual DbSet<comment1> comments1 { get; set; }

    public virtual DbSet<comment_sync_queue> comment_sync_queues { get; set; }

    public virtual DbSet<comment_type> comment_types { get; set; }

    public virtual DbSet<comment_version> comment_versions { get; set; }

    public virtual DbSet<customer> customers { get; set; }

    public virtual DbSet<department> departments { get; set; }

    public virtual DbSet<email_preference> email_preferences { get; set; }

    public virtual DbSet<email_type> email_types { get; set; }

    public virtual DbSet<hold_reason> hold_reasons { get; set; }

    public virtual DbSet<inquiry_template> inquiry_templates { get; set; }

    public virtual DbSet<leave> leaves { get; set; }

    public virtual DbSet<leave1> leaves1 { get; set; }

    public virtual DbSet<leave_type> leave_types { get; set; }

    public virtual DbSet<member> members { get; set; }

    public virtual DbSet<member1> members1 { get; set; }

    public virtual DbSet<member_customer_xref> member_customer_xrefs { get; set; }

    public virtual DbSet<member_department_xref> member_department_xrefs { get; set; }

    public virtual DbSet<permission> permissions { get; set; }

    public virtual DbSet<pool> pools { get; set; }

    public virtual DbSet<pool_application_xref> pool_application_xrefs { get; set; }

    public virtual DbSet<pool_member_xref> pool_member_xrefs { get; set; }

    public virtual DbSet<priority> priorities { get; set; }

    public virtual DbSet<project_status> project_statuses { get; set; }

    public virtual DbSet<project_status1> project_statuses1 { get; set; }

    public virtual DbSet<requirements_met_score> requirements_met_scores { get; set; }

    public virtual DbSet<resolution_contact_method> resolution_contact_methods { get; set; }

    public virtual DbSet<security_role> security_roles { get; set; }

    public virtual DbSet<security_role_member_xref> security_role_member_xrefs { get; set; }

    public virtual DbSet<security_role_permission_xref> security_role_permission_xrefs { get; set; }

    public virtual DbSet<setting> settings { get; set; }

    public virtual DbSet<swivel_change_detail> swivel_change_details { get; set; }

    public virtual DbSet<swivel_update> swivel_updates { get; set; }

    public virtual DbSet<tag> tags { get; set; }

    public virtual DbSet<task> tasks { get; set; }

    public virtual DbSet<task1> tasks1 { get; set; }

    public virtual DbSet<task_status> task_statuses { get; set; }

    public virtual DbSet<task_type> task_types { get; set; }

    public virtual DbSet<ticket> tickets { get; set; }

    public virtual DbSet<ticket1> tickets1 { get; set; }

    public virtual DbSet<ticket_status> ticket_statuses { get; set; }

    public virtual DbSet<ticket_type> ticket_types { get; set; }

    public virtual DbSet<time> times { get; set; }

    public virtual DbSet<time1> times1 { get; set; }

    public virtual DbSet<v2_time> v2_times { get; set; }

    public virtual DbSet<v_CAUT> v_CAUTs { get; set; }

    public virtual DbSet<v_CAUT_max> v_CAUT_maxes { get; set; }

    public virtual DbSet<v_LMT_eligible_ticket> v_LMT_eligible_tickets { get; set; }

    public virtual DbSet<v_LMT_project> v_LMT_projects { get; set; }

    public virtual DbSet<v_activity> v_activities { get; set; }

    public virtual DbSet<v_allocation> v_allocations { get; set; }

    public virtual DbSet<v_am_project> v_am_projects { get; set; }

    public virtual DbSet<v_application> v_applications { get; set; }

    public virtual DbSet<v_assignee> v_assignees { get; set; }

    public virtual DbSet<v_assignment> v_assignments { get; set; }

    public virtual DbSet<v_assignment_billing_info> v_assignment_billing_infos { get; set; }

    public virtual DbSet<v_assignment_creation_info> v_assignment_creation_infos { get; set; }

    public virtual DbSet<v_cal_month> v_cal_months { get; set; }

    public virtual DbSet<v_cgi_month> v_cgi_months { get; set; }

    public virtual DbSet<v_comment_descr> v_comment_descrs { get; set; }

    public virtual DbSet<v_comment_soln> v_comment_solns { get; set; }

    public virtual DbSet<v_department> v_departments { get; set; }

    public virtual DbSet<v_forecast> v_forecasts { get; set; }

    public virtual DbSet<v_inquiry> v_inquiries { get; set; }

    public virtual DbSet<v_member_customer_xref> v_member_customer_xrefs { get; set; }

    public virtual DbSet<v_member_department_xref> v_member_department_xrefs { get; set; }

    public virtual DbSet<v_pool_application_xref> v_pool_application_xrefs { get; set; }

    public virtual DbSet<v_pool_member_xref> v_pool_member_xrefs { get; set; }

    public virtual DbSet<v_pool_ticket> v_pool_tickets { get; set; }

    public virtual DbSet<v_security> v_securities { get; set; }

    public virtual DbSet<v_task> v_tasks { get; set; }

    public virtual DbSet<v_ticket> v_tickets { get; set; }

    public virtual DbSet<v_ticket_dept> v_ticket_depts { get; set; }

    public virtual DbSet<v_time> v_times { get; set; }

    public virtual DbSet<v_time_all> v_time_alls { get; set; }

    public virtual DbSet<v_week> v_weeks { get; set; }

    public virtual DbSet<va_CAUT> va_CAUTs { get; set; }

    public virtual DbSet<va_LMT_project> va_LMT_projects { get; set; }

    public virtual DbSet<va_activity> va_activities { get; set; }

    public virtual DbSet<va_am_project> va_am_projects { get; set; }

    public virtual DbSet<va_application> va_applications { get; set; }

    public virtual DbSet<va_assignee> va_assignees { get; set; }

    public virtual DbSet<va_assignment> va_assignments { get; set; }

    public virtual DbSet<va_customer> va_customers { get; set; }

    public virtual DbSet<va_department> va_departments { get; set; }

    public virtual DbSet<va_member> va_members { get; set; }

    public virtual DbSet<va_member_customer_xref> va_member_customer_xrefs { get; set; }

    public virtual DbSet<va_member_department_xref> va_member_department_xrefs { get; set; }

    public virtual DbSet<va_pool_application_xref> va_pool_application_xrefs { get; set; }

    public virtual DbSet<va_pool_member_xref> va_pool_member_xrefs { get; set; }

    public virtual DbSet<va_task> va_tasks { get; set; }

    public virtual DbSet<va_ticket> va_tickets { get; set; }

    public virtual DbSet<va_ticket_task> va_ticket_tasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AspNetRole>(entity =>
        {
            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetRoleClaim>(entity =>
        {
            entity.HasIndex(e => e.ClaimId, "IX_AspNetRoleClaims_ClaimId");

            entity.HasIndex(e => e.RoleId, "IX_AspNetRoleClaims_RoleId");

            entity.HasIndex(e => new { e.RoleId, e.ClaimId }, "UX_AspNetRoleClaims_RoleId_ClaimId")
                .IsUnique()
                .HasFilter("([ClaimId] IS NOT NULL)");

            entity.Property(e => e.DisplayName).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);

            entity.HasOne(d => d.Claim).WithMany(p => p.AspNetRoleClaims).HasForeignKey(d => d.ClaimId);

            entity.HasOne(d => d.Role).WithMany(p => p.AspNetRoleClaims).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<AspNetUser>(entity =>
        {
            entity.HasIndex(e => e.NormalizedEmail, "EmailIndex");

            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.EnterpriseId).HasMaxLength(60);
            entity.Property(e => e.FirstName).HasMaxLength(128);
            entity.Property(e => e.LastName).HasMaxLength(128);
            entity.Property(e => e.MemberPsaNumber).HasMaxLength(60);
            entity.Property(e => e.MemberTaxLocation).HasMaxLength(60);
            entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
            entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
            entity.Property(e => e.ShortName).HasMaxLength(60);
            entity.Property(e => e.UserName).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetUserClaim>(entity =>
        {
            entity.HasIndex(e => e.UserId, "IX_AspNetUserClaims_UserId");

            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<AspNetUserLogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

            entity.HasIndex(e => e.UserId, "IX_AspNetUserLogins_UserId");

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.ProviderKey).HasMaxLength(128);
        });

        modelBuilder.Entity<AspNetUserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId });

            entity.HasIndex(e => e.RoleId, "IX_AspNetUserRoles_RoleId");

            entity.HasOne(d => d.Role).WithMany(p => p.AspNetUserRoles).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<AspNetUserToken>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.Name).HasMaxLength(128);
        });

        modelBuilder.Entity<CAUT>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CAUT", "conv");

            entity.Property(e => e.CAUT_auth_by)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CAUT_comment)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.CAUT_date).HasColumnType("datetime");
            entity.Property(e => e.CUD_AGREED_UPON_TIMEFRAME).HasColumnType("datetime");
        });

        modelBuilder.Entity<CAUT1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CAUT");

            entity.HasIndex(e => e.ticket_id, "IX_CAUT_ticket_id");

            entity.Property(e => e.CAUT_auth_by)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CAUT_comment)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.CAUT_date).HasColumnType("datetime");
            entity.Property(e => e.CAUT_granted_date).HasColumnType("datetime");
            entity.Property(e => e.created_by).HasMaxLength(128);
            entity.Property(e => e.created_by_user_id).HasMaxLength(450);
            entity.Property(e => e.last_modified_by).HasMaxLength(128);
            entity.Property(e => e.last_modified_by_user_id).HasMaxLength(450);
        });

        modelBuilder.Entity<CAUT_reason>(entity =>
        {
            entity.HasKey(e => e.CAUT_reason_id).HasName("PK__CAUT_rea__917B7F1FBD91EE4A");

            entity.ToTable("CAUT_reason");

            entity.Property(e => e.CAUT_reason_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ClaimCatalog>(entity =>
        {
            entity.HasKey(e => e.ClaimId);

            entity.ToTable("ClaimCatalog");

            entity.HasIndex(e => e.Category, "IX_ClaimCatalog_Category");

            entity.HasIndex(e => e.NormalizedValue, "UX_ClaimCatalog_NormalizedValue").IsUnique();

            entity.Property(e => e.Category).HasMaxLength(128);
            entity.Property(e => e.ClaimType).HasMaxLength(256);
            entity.Property(e => e.ClaimValue).HasMaxLength(256);
            entity.Property(e => e.CreatedUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.DisplayName).HasMaxLength(256);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.NormalizedValue).HasMaxLength(256);
        });

        modelBuilder.Entity<FKModificationLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__FKModifi__5E548648EEC85B65");

            entity.ToTable("FKModificationLog");

            entity.Property(e => e.RunAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.fk_name).HasMaxLength(128);
            entity.Property(e => e.note).HasMaxLength(4000);
            entity.Property(e => e.parent_schema).HasMaxLength(128);
            entity.Property(e => e.parent_table).HasMaxLength(128);
        });

        modelBuilder.Entity<PSA>(entity =>
        {
            entity.HasKey(e => e.PSA_id).HasName("PK__PSA__02D8ACDCCC846426");

            entity.ToTable("PSA");

            entity.Property(e => e.PSA_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.PSA_project_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.customer).WithMany(p => p.PSAs)
                .HasForeignKey(d => d.customer_id)
                .HasConstraintName("FK__PSA__customer_id__5AEE82B9");
        });

        modelBuilder.Entity<PSA_billing_action>(entity =>
        {
            entity.HasKey(e => e.PSA_billing_action_id).HasName("PK__PSA_bill__01A14B8153BE30A6");

            entity.ToTable("PSA_billing_action");

            entity.Property(e => e.PSA_billing_action_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PSA_lock_override>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PSA_lock_override");

            entity.HasIndex(e => new { e.PSA_ID, e.member_id }, "NonClusteredIndex-20250310-154745").IsUnique();

            entity.Property(e => e.unlock_end_date).HasColumnType("datetime");
            entity.Property(e => e.unlock_start_date).HasColumnType("datetime");

            entity.HasOne(d => d.PSA).WithMany()
                .HasForeignKey(d => d.PSA_ID)
                .HasConstraintName("FK__PSA_lock___PSA_I__1F63A897");

            entity.HasOne(d => d.member).WithMany()
                .HasForeignKey(d => d.member_id)
                .HasConstraintName("FK__PSA_lock___membe__2057CCD0");
        });

        modelBuilder.Entity<TicketChangeHistory>(entity =>
        {
            entity.ToTable("TicketChangeHistory");

            entity.HasIndex(e => e.ChangeTypeId, "IX_TicketChangeHistory_ChangeTypeId");

            entity.HasIndex(e => e.EntityTypeId, "IX_TicketChangeHistory_EntityTypeId");

            entity.HasIndex(e => e.RelatedEntityId, "IX_TicketChangeHistory_RelatedEntityId");

            entity.HasIndex(e => new { e.TicketId, e.ChangeTypeId }, "IX_TicketChangeHistory_TicketId_ChangeTypeId");

            entity.HasIndex(e => new { e.TicketId, e.ChangedAt }, "IX_TicketChangeHistory_TicketId_ChangedAt");

            entity.Property(e => e.TicketChangeHistoryId).ValueGeneratedNever();
            entity.Property(e => e.ChangedByDisplayName).HasMaxLength(256);
            entity.Property(e => e.ExternalRef).HasMaxLength(64);
            entity.Property(e => e.FieldName).HasMaxLength(128);
            entity.Property(e => e.Message).HasMaxLength(2048);

            entity.HasOne(d => d.ChangeType).WithMany(p => p.TicketChangeHistories)
                .HasForeignKey(d => d.ChangeTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.EntityType).WithMany(p => p.TicketChangeHistories)
                .HasForeignKey(d => d.EntityTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketChangeHistories).HasForeignKey(d => d.TicketId);
        });

        modelBuilder.Entity<TicketHistoryChangeTypeLkp>(entity =>
        {
            entity.ToTable("TicketHistoryChangeTypeLkp");

            entity.HasIndex(e => e.Code, "IX_TicketHistoryChangeTypeLkp_Code").IsUnique();

            entity.HasIndex(e => e.EntityTypeId, "IX_TicketHistoryChangeTypeLkp_EntityTypeId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(64);
            entity.Property(e => e.DisplayName).HasMaxLength(128);

            entity.HasOne(d => d.EntityType).WithMany(p => p.TicketHistoryChangeTypeLkps).HasForeignKey(d => d.EntityTypeId);
        });

        modelBuilder.Entity<TicketHistoryEntityTypeLkp>(entity =>
        {
            entity.ToTable("TicketHistoryEntityTypeLkp");

            entity.HasIndex(e => e.Code, "IX_TicketHistoryEntityTypeLkp_Code").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(64);
            entity.Property(e => e.DisplayName).HasMaxLength(128);
        });

        modelBuilder.Entity<activity>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("activity", "conv");

            entity.Property(e => e.Lang_Text)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<activity1>(entity =>
        {
            entity.HasKey(e => e.activity_id).HasName("PK__activity__482FBD637F5B69FE");

            entity.ToTable("activity");

            entity.Property(e => e.activity_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.PSA_billing_action).WithMany(p => p.activity1s)
                .HasForeignKey(d => d.PSA_billing_action_ID)
                .HasConstraintName("FK__activity__PSA_bi__5FB337D6");

            entity.HasOne(d => d.PSA).WithMany(p => p.activity1s)
                .HasForeignKey(d => d.PSA_id)
                .HasConstraintName("FK__activity__PSA_id__5EBF139D");
        });

        modelBuilder.Entity<application>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("application", "conv");

            entity.Property(e => e.customer_application_number)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.display_name)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ivProdData_Text)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<application1>(entity =>
        {
            entity.HasKey(e => e.application_id).HasName("PK__applicat__3BCBDCF28BD46A6F");

            entity.ToTable("application");

            entity.Property(e => e.application_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.customer_application_num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.display_name)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.application_type).WithMany(p => p.application1s)
                .HasForeignKey(d => d.application_type_id)
                .HasConstraintName("FK__applicati__appli__6383C8BA");

            entity.HasOne(d => d.customer).WithMany(p => p.application1s)
                .HasForeignKey(d => d.customer_id)
                .HasConstraintName("FK__applicati__custo__6477ECF3");
        });

        modelBuilder.Entity<application_type>(entity =>
        {
            entity.HasKey(e => e.application_type_id).HasName("PK__applicat__95BE6E3AD86B003A");

            entity.ToTable("application_type");

            entity.Property(e => e.application_type_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<attachment>(entity =>
        {
            entity.HasKey(e => e.attachment_id);

            entity.Property(e => e.attachment_id).ValueGeneratedNever();
            entity.Property(e => e.file_name).HasMaxLength(255);
            entity.Property(e => e.file_type).HasMaxLength(16);
            entity.Property(e => e.uploaded_by).HasMaxLength(255);
        });

        modelBuilder.Entity<bug_attachment>(entity =>
        {
            entity.HasKey(e => e.attachment_id);

            entity.ToTable("bug_attachment");

            entity.HasIndex(e => e.bug_report_id, "IX_bug_attachment_bug_report_id");

            entity.HasIndex(e => new { e.bug_report_id, e.stored_file_name }, "IX_bug_attachment_bug_report_id_stored_file_name").IsUnique();

            entity.Property(e => e.attachment_id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.content_type).HasMaxLength(127);
            entity.Property(e => e.file_name).HasMaxLength(260);
            entity.Property(e => e.relative_path).HasMaxLength(400);
            entity.Property(e => e.stored_file_name).HasMaxLength(260);
            entity.Property(e => e.uploaded_at).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.uploaded_by).HasMaxLength(100);

            entity.HasOne(d => d.bug_report).WithMany(p => p.bug_attachments).HasForeignKey(d => d.bug_report_id);
        });

        modelBuilder.Entity<bug_report>(entity =>
        {
            entity.HasKey(e => e.bug_report_id);

            entity.ToTable("bug_report");

            entity.HasIndex(e => new { e.module, e.created_at }, "IX_bug_report_module_created_at");

            entity.HasIndex(e => e.status, "IX_bug_report_status");

            entity.Property(e => e.created_at).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.created_by).HasMaxLength(100);
            entity.Property(e => e.module).HasMaxLength(100);
            entity.Property(e => e.title).HasMaxLength(200);
        });

        modelBuilder.Entity<comment>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("comment", "conv");

            entity.Property(e => e.Source_field)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.comment_text).IsUnicode(false);
            entity.Property(e => e.comment_time).HasColumnType("datetime");
        });

        modelBuilder.Entity<comment1>(entity =>
        {
            entity.HasKey(e => e.comment_id).HasName("PK__comment__E7957687A7A7F7D9");

            entity.ToTable("comment");

            entity.HasIndex(e => new { e.ticket_id, e.comment_type_id }, "IX_Comment_TicketId_CommentTypeId");

            entity.Property(e => e.comment_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e._internal).HasColumnName("internal");
            entity.Property(e => e.comment_created).HasColumnType("datetime");
            entity.Property(e => e.comment_modified).HasColumnType("datetime");
            entity.Property(e => e.comment_text).IsUnicode(false);
            entity.Property(e => e.created_by).HasMaxLength(450);
            entity.Property(e => e.locked_at).HasColumnType("datetime");
            entity.Property(e => e.locked_by).HasMaxLength(450);
            entity.Property(e => e.modified_by).HasMaxLength(450);

            entity.HasOne(d => d.comment_type).WithMany(p => p.comment1s)
                .HasForeignKey(d => d.comment_type_id)
                .HasConstraintName("FK__comment__comment__6442E2C9");

            entity.HasOne(d => d.ticket).WithMany(p => p.comment1s)
                .HasForeignKey(d => d.ticket_id)
                .HasConstraintName("FK__comment__ticket___634EBE90");
        });

        modelBuilder.Entity<comment_sync_queue>(entity =>
        {
            entity.HasKey(e => e.queue_id).HasName("PK__comment_sync_queue__XXXXXXXX");

            entity.ToTable("comment_sync_queue");

            entity.HasIndex(e => e.comment_version_id, "UQ_comment_sync_queue_version_id").IsUnique();

            entity.Property(e => e.queue_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.created_at).HasColumnType("datetime");
            entity.Property(e => e.external_reference_id)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.processed_at).HasColumnType("datetime");
            entity.Property(e => e.sync_status)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.comment_version).WithOne(p => p.comment_sync_queue)
                .HasForeignKey<comment_sync_queue>(d => d.comment_version_id)
                .HasConstraintName("FK__comment_sync_queue__comment_version_id");
        });

        modelBuilder.Entity<comment_type>(entity =>
        {
            entity.HasKey(e => e.comment_type_id).HasName("PK__comment___16379AD6914D962C");

            entity.ToTable("comment_type");

            entity.Property(e => e.comment_type_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<comment_version>(entity =>
        {
            entity.HasKey(e => e.comment_version_id).HasName("PK__comment_version__XXXXXXXX");

            entity.ToTable("comment_version");

            entity.HasIndex(e => new { e.comment_id, e.version_number }, "UX_comment_version").IsUnique();

            entity.Property(e => e.comment_version_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.comment_text).IsUnicode(false);
            entity.Property(e => e.created_at).HasColumnType("datetime");
            entity.Property(e => e.created_by).HasMaxLength(450);
            entity.Property(e => e.edit_reason)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.comment).WithMany(p => p.comment_versions)
                .HasForeignKey(d => d.comment_id)
                .HasConstraintName("FK__comment_version__comment_id");
        });

        modelBuilder.Entity<customer>(entity =>
        {
            entity.HasKey(e => e.customer_id).HasName("PK__customer__CD65CB8542C2CAE5");

            entity.ToTable("customer");

            entity.Property(e => e.customer_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<department>(entity =>
        {
            entity.HasKey(e => e.department_id).HasName("PK__departme__C22324221CCAE33E");

            entity.ToTable("department");

            entity.Property(e => e.department_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.short_name)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.customer).WithMany(p => p.departments)
                .HasForeignKey(d => d.customer_id)
                .HasConstraintName("FK__departmen__custo__32AB8735");

            entity.HasOne(d => d.pool).WithMany(p => p.departments)
                .HasForeignKey(d => d.pool_id)
                .HasConstraintName("FK__departmen__pool___3E923B2D");
        });

        modelBuilder.Entity<email_preference>(entity =>
        {
            entity.HasKey(e => e.pref_id).HasName("PK__email_pr__F94C4B3DB9D641F6");

            entity.ToTable("email_preference");

            entity.Property(e => e.pref_id).ValueGeneratedNever();

            entity.HasOne(d => d.email_type).WithMany(p => p.email_preferences)
                .HasForeignKey(d => d.email_type_id)
                .HasConstraintName("FK__email_pre__email__07CC1628");

            entity.HasOne(d => d.member).WithMany(p => p.email_preferences)
                .HasForeignKey(d => d.member_id)
                .HasConstraintName("FK__email_pre__membe__06D7F1EF");
        });

        modelBuilder.Entity<email_type>(entity =>
        {
            entity.HasKey(e => e.email_type_id).HasName("PK__email_ty__67515117BE046ABA");

            entity.ToTable("email_type");

            entity.Property(e => e.email_type_id).ValueGeneratedNever();
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<hold_reason>(entity =>
        {
            entity.HasKey(e => e.hold_reason_id).HasName("PK__hold_rea__95CDB4FF487A8370");

            entity.ToTable("hold_reason");

            entity.Property(e => e.hold_reason_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<inquiry_template>(entity =>
        {
            entity.HasKey(e => e.inquiry_template_id);

            entity.ToTable("inquiry_template");

            entity.HasIndex(e => e.name, "UX_inquiry_template_name").IsUnique();

            entity.Property(e => e.inquiry_template_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.created_by_user_id)
                .HasMaxLength(450)
                .IsUnicode(false);
            entity.Property(e => e.name)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.updated_by_user_id)
                .HasMaxLength(450)
                .IsUnicode(false);
        });

        modelBuilder.Entity<leave>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("leave", "conv");

            entity.Property(e => e.Lang_ItemDataText)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TRC_code)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.TSD_Comment)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.TSD_DateEntered).HasColumnType("datetime");
            entity.Property(e => e.TSD_DateMod).HasColumnType("datetime");
            entity.Property(e => e.TSD_EnteredBy)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TSD_LastModifBy)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TSH_Client_ID)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TSH_Date).HasColumnType("datetime");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.leave_display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ts_comment)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.ts_date).HasColumnType("datetime");
            entity.Property(e => e.ts_entered_date).HasColumnType("datetime");
            entity.Property(e => e.ts_updated_date).HasColumnType("datetime");

            entity.HasOne(d => d.member).WithMany()
                .HasForeignKey(d => d.member_id)
                .HasConstraintName("FK__leave__member_id__3B4BBA2E");

            entity.HasOne(d => d.ts_entered_byNavigation).WithMany()
                .HasForeignKey(d => d.ts_entered_by)
                .HasConstraintName("FK__leave__ts_entere__396371BC");

            entity.HasOne(d => d.ts_updated_byNavigation).WithMany()
                .HasForeignKey(d => d.ts_updated_by)
                .HasConstraintName("FK__leave__ts_update__3A5795F5");
        });

        modelBuilder.Entity<leave1>(entity =>
        {
            entity.HasKey(e => e.leave_id).HasName("PK__leave__743350BC92115800");

            entity.ToTable("leave");

            entity.Property(e => e.leave_id).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.leave_type).WithMany(p => p.leave1s)
                .HasForeignKey(d => d.leave_type_id)
                .HasConstraintName("FK__leave__leave_typ__6A50C1DA");

            entity.HasOne(d => d.member).WithMany(p => p.leave1s)
                .HasForeignKey(d => d.member_id)
                .HasConstraintName("FK__leave__member_id__6B44E613");
        });

        modelBuilder.Entity<leave_type>(entity =>
        {
            entity.HasKey(e => e.leave_type_id).HasName("PK__leave_ty__727714D4B497E9D4");

            entity.ToTable("leave_type");

            entity.Property(e => e.leave_type_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.TRC_code)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<member>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("member", "conv");

            entity.Property(e => e.Client_EMail)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Client_FirstName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Client_LastName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Client_UserName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Client_Userdef1)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.enterprise_id)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_PSA_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.member_email)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.member_first_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_last_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_short_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_tax_location)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<member1>(entity =>
        {
            entity.HasKey(e => e.member_id).HasName("PK__member__B29B8534D785325C");

            entity.ToTable("member");

            entity.Property(e => e.member_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.enterprise_id)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_PSA_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.member_email)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.member_first_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_last_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_short_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_tax_location)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasMany(d => d.delegates).WithMany(p => p.members)
                .UsingEntity<Dictionary<string, object>>(
                    "member_timesheet_delegate_xref",
                    r => r.HasOne<member1>().WithMany()
                        .HasForeignKey("delegate_id")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_member_timesheet_delegate_xref_delegate"),
                    l => l.HasOne<member1>().WithMany()
                        .HasForeignKey("member_id")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_member_timesheet_delegate_xref_member"),
                    j =>
                    {
                        j.HasKey("member_id", "delegate_id");
                        j.ToTable("member_timesheet_delegate_xref");
                        j.IndexerProperty<Guid>("member_id");
                        j.IndexerProperty<Guid>("delegate_id");
                    });

            entity.HasMany(d => d.members).WithMany(p => p.delegates)
                .UsingEntity<Dictionary<string, object>>(
                    "member_timesheet_delegate_xref",
                    r => r.HasOne<member1>().WithMany()
                        .HasForeignKey("member_id")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_member_timesheet_delegate_xref_member"),
                    l => l.HasOne<member1>().WithMany()
                        .HasForeignKey("delegate_id")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_member_timesheet_delegate_xref_delegate"),
                    j =>
                    {
                        j.HasKey("member_id", "delegate_id");
                        j.ToTable("member_timesheet_delegate_xref");
                        j.IndexerProperty<Guid>("member_id");
                        j.IndexerProperty<Guid>("delegate_id");
                    });
        });

        modelBuilder.Entity<member_customer_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("member_customer_xref");

            entity.HasOne(d => d.customer).WithMany()
                .HasForeignKey(d => d.customer_id)
                .HasConstraintName("FK__member_cu__custo__6FE99F9F");

            entity.HasOne(d => d.member).WithMany()
                .HasForeignKey(d => d.member_id)
                .HasConstraintName("FK__member_cu__membe__6EF57B66");
        });

        modelBuilder.Entity<member_department_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("member_department_xref");

            entity.HasOne(d => d.department).WithMany()
                .HasForeignKey(d => d.department_id)
                .HasConstraintName("FK__member_de__depar__3587F3E0");

            entity.HasOne(d => d.member).WithMany()
                .HasForeignKey(d => d.member_id)
                .HasConstraintName("FK__member_de__membe__3493CFA7");
        });

        modelBuilder.Entity<permission>(entity =>
        {
            entity.HasKey(e => e.permission_id).HasName("PK__permissi__E5331AFAA4F8312F");

            entity.ToTable("permission");

            entity.Property(e => e.permission_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<pool>(entity =>
        {
            entity.HasKey(e => e.pool_id).HasName("PK__pool__E3EB750962AF264E");

            entity.ToTable("pool");

            entity.Property(e => e.pool_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<pool_application_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("pool_application_xref");

            entity.HasOne(d => d.application).WithMany()
                .HasForeignKey(d => d.application_id)
                .HasConstraintName("FK__pool_appl__appli__6A30C649");

            entity.HasOne(d => d.pool).WithMany()
                .HasForeignKey(d => d.pool_id)
                .HasConstraintName("FK__pool_appl__pool___693CA210");
        });

        modelBuilder.Entity<pool_member_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("pool_member_xref");

            entity.HasOne(d => d.member).WithMany()
                .HasForeignKey(d => d.member_id)
                .HasConstraintName("FK__pool_memb__membe__6754599E");

            entity.HasOne(d => d.pool).WithMany()
                .HasForeignKey(d => d.pool_id)
                .HasConstraintName("FK__pool_memb__pool___66603565");
        });

        modelBuilder.Entity<priority>(entity =>
        {
            entity.HasKey(e => e.priority_id).HasName("PK__priority__EE32578566D80695");

            entity.ToTable("priority");

            entity.Property(e => e.priority_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.priority_descr)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<project_status>(entity =>
        {
            entity.HasKey(e => e.project_status_id).HasName("PK__project___1932924C70C6647D");

            entity.ToTable("project_status", "am");

            entity.Property(e => e.project_status_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<project_status1>(entity =>
        {
            entity.HasKey(e => e.project_status_id).HasName("PK__project___1932924C2482A03D");

            entity.ToTable("project_status");

            entity.Property(e => e.project_status_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<requirements_met_score>(entity =>
        {
            entity.HasKey(e => e.requirements_met_id).HasName("PK__requirem__D4AC62EE4B7CF1E5");

            entity.ToTable("requirements_met_score");

            entity.Property(e => e.requirements_met_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<resolution_contact_method>(entity =>
        {
            entity.HasKey(e => e.resolution_contact_method_id).HasName("PK__resoluti__4B6D0451A8E6C643");

            entity.ToTable("resolution_contact_method");

            entity.Property(e => e.resolution_contact_method_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<security_role>(entity =>
        {
            entity.HasKey(e => e.security_role_id).HasName("PK__security__CD8D2B1842E0CB80");

            entity.ToTable("security_role");

            entity.Property(e => e.security_role_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<security_role_member_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("security_role_member_xref");

            entity.HasOne(d => d.member).WithMany()
                .HasForeignKey(d => d.member_id)
                .HasConstraintName("FK__security___membe__6D0D32F4");

            entity.HasOne(d => d.security_role).WithMany()
                .HasForeignKey(d => d.security_role_id)
                .HasConstraintName("FK__security___secur__6C190EBB");
        });

        modelBuilder.Entity<security_role_permission_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("security_role_permission_xref");

            entity.HasOne(d => d.permission).WithMany()
                .HasForeignKey(d => d.permission_id)
                .HasConstraintName("FK__security___permi__75A278F5");

            entity.HasOne(d => d.security_role).WithMany()
                .HasForeignKey(d => d.security_role_id)
                .HasConstraintName("FK__security___secur__74AE54BC");
        });

        modelBuilder.Entity<setting>(entity =>
        {
            entity.HasKey(e => e.setting_id);

            entity.ToTable("setting");

            entity.Property(e => e.setting_id).HasDefaultValueSql("(newid())", "DF_setting_setting_id");
            entity.Property(e => e.name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.value)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.member).WithMany(p => p.settings)
                .HasForeignKey(d => d.member_id)
                .HasConstraintName("FK_setting_member");
        });

        modelBuilder.Entity<swivel_change_detail>(entity =>
        {
            entity.HasKey(e => e.change_id).HasName("PK__swivel_c__F4EFE5965162787D");

            entity.ToTable("swivel_change_detail");

            entity.Property(e => e.change_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.change_type).HasMaxLength(100);
            entity.Property(e => e.created_date)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.updated_date).HasColumnType("datetime");
        });

        modelBuilder.Entity<swivel_update>(entity =>
        {
            entity.HasKey(e => e.swivel_id);

            entity.HasIndex(e => e.change_id, "IX_swivel_updates_change_id");

            entity.HasIndex(e => e.sender_id, "IX_swivel_updates_sender_id");

            entity.HasIndex(e => e.ticket_id, "IX_swivel_updates_ticket_id");

            entity.HasIndex(e => e.user_id, "IX_swivel_updates_user_id");

            entity.Property(e => e.swivel_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.AuthorizedBy).HasMaxLength(128);
            entity.Property(e => e.caut_comment).HasMaxLength(250);
            entity.Property(e => e.caut_reason).HasMaxLength(100);
            entity.Property(e => e.change_detail).HasMaxLength(512);
            entity.Property(e => e.created_by_user).HasMaxLength(120);
            entity.Property(e => e.created_date).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.snow_id).HasMaxLength(100);
            entity.Property(e => e.updated_by_user).HasMaxLength(120);
            entity.Property(e => e.updated_date).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.user_name).HasMaxLength(128);

            entity.HasOne(d => d.change).WithMany(p => p.swivel_updates).HasForeignKey(d => d.change_id);

            entity.HasOne(d => d.sender).WithMany(p => p.swivel_updates)
                .HasForeignKey(d => d.sender_id)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.ticket).WithMany(p => p.swivel_updates).HasForeignKey(d => d.ticket_id);
        });

        modelBuilder.Entity<tag>(entity =>
        {
            entity.HasKey(e => e.tag_id).HasName("PK__tag__4296A2B6189BEF64");

            entity.ToTable("tag");

            entity.Property(e => e.tag_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.tag1)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("tag");

            entity.HasOne(d => d.ticket).WithMany(p => p.tags)
                .HasForeignKey(d => d.ticket_id)
                .HasConstraintName("FK__tag__ticket_id__251C81ED");
        });

        modelBuilder.Entity<task>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("task", "conv");

            entity.HasIndex(e => new { e.Task_Call_ID, e.C2_Task_ID, e.Task_Client_ID }, "x1_task");

            entity.Property(e => e.DD_Title)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DriverNavigator)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Task_Client_ID)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Task_DateClosed).HasColumnType("datetime");
            entity.Property(e => e.Task_DateEntered).HasColumnType("datetime");
            entity.Property(e => e.complete_date).HasColumnType("datetime");
            entity.Property(e => e.start_date).HasColumnType("datetime");
            entity.Property(e => e.task_description)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<task1>(entity =>
        {
            entity.HasKey(e => e.task_id).HasName("PK__task__0492148D127ACC5F");

            entity.ToTable("task");

            entity.HasIndex(e => e.member_id, "IX_task_member_id");

            entity.HasIndex(e => e.ticket_id, "IX_task_ticket_id");

            entity.HasIndex(e => new { e.ticket_id, e.member_id, e.application_id }, "IX_task_ticket_member_application");

            entity.Property(e => e.task_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.complete_date).HasColumnType("datetime");
            entity.Property(e => e.start_date).HasColumnType("datetime");
            entity.Property(e => e.task_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.task_due_date).HasColumnType("datetime");

            entity.HasOne(d => d.activity).WithMany(p => p.task1s)
                .HasForeignKey(d => d.activity_id)
                .HasConstraintName("FK__task__activity_i__4E53A1AA");

            entity.HasOne(d => d.application).WithMany(p => p.task1s)
                .HasForeignKey(d => d.application_id)
                .HasConstraintName("FK__task__applicatio__4F47C5E3");

            entity.HasOne(d => d.member).WithMany(p => p.task1s)
                .HasForeignKey(d => d.member_id)
                .HasConstraintName("FK__task__member_id__4B7734FF");

            entity.HasOne(d => d.task_status).WithMany(p => p.task1s)
                .HasForeignKey(d => d.task_status_id)
                .HasConstraintName("FK__task__task_statu__4D5F7D71");

            entity.HasOne(d => d.task_type).WithMany(p => p.task1s)
                .HasForeignKey(d => d.task_type_id)
                .HasConstraintName("FK__task__task_type___4C6B5938");

            entity.HasOne(d => d.ticket).WithMany(p => p.task1s)
                .HasForeignKey(d => d.ticket_id)
                .HasConstraintName("FK__task__ticket_id__4A8310C6");
        });

        modelBuilder.Entity<task_status>(entity =>
        {
            entity.HasKey(e => e.task_status_id).HasName("PK__task_sta__06509A8BECFB20D0");

            entity.ToTable("task_status");

            entity.Property(e => e.task_status_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<task_type>(entity =>
        {
            entity.HasKey(e => e.task_type_id).HasName("PK__task_typ__F26AD3149B384CD4");

            entity.ToTable("task_type");

            entity.Property(e => e.task_type_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ticket>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ticket", "conv");

            entity.HasIndex(e => e.Call_ID, "i1_ticket_lookup");

            entity.Property(e => e.CUD_ACCEPT_DATE).HasColumnType("datetime");
            entity.Property(e => e.CUD_CAB_DUE_DATE).HasColumnType("datetime");
            entity.Property(e => e.CUD_COMPLETED_DATE).HasColumnType("datetime");
            entity.Property(e => e.CUD_DATE_REQUIRED).HasColumnType("datetime");
            entity.Property(e => e.CUD_DISPATCHED_DATE).HasColumnType("datetime");
            entity.Property(e => e.CUD_ENPOINT_CASE_NUMBER)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.CUD_ESTIMATED_COST).HasColumnType("numeric(20, 8)");
            entity.Property(e => e.CUD_IMPLEMENTATION_DATE).HasColumnType("datetime");
            entity.Property(e => e.CUD_INTERNAL_REFERENCE)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.CUD_NON_CRIT_SCHED1).HasColumnType("datetime");
            entity.Property(e => e.CUD_NON_CRIT_SCHED2).HasColumnType("datetime");
            entity.Property(e => e.CUD_PROPOSALDELIVERERYDATE).HasColumnType("datetime");
            entity.Property(e => e.CUD_RESOLUTION_DATE).HasColumnType("datetime");
            entity.Property(e => e.CUD_RESOLUTION_NAME)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.Call_DateCompleted).HasColumnType("datetime");
            entity.Property(e => e.Call_DateEntered).HasColumnType("datetime");
            entity.Property(e => e.Call_DateMod).HasColumnType("datetime");
            entity.Property(e => e.Call_DatePromise).HasColumnType("datetime");
            entity.Property(e => e.Call_DateScheduled).HasColumnType("datetime");
            entity.Property(e => e.Call_Summary)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Call_Userdef3)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.Call_Userdef6)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.SRCA_ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.carb_due_date).HasColumnType("datetime");
            entity.Property(e => e.closed_date).HasColumnType("datetime");
            entity.Property(e => e.created_date).HasColumnType("datetime");
            entity.Property(e => e.customer_ticket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.implementation_date).HasColumnType("datetime");
            entity.Property(e => e.long_description).HasColumnType("text");
            entity.Property(e => e.modified_date).HasColumnType("datetime");
            entity.Property(e => e.project_end_date).HasColumnType("datetime");
            entity.Property(e => e.project_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.project_start_date).HasColumnType("datetime");
            entity.Property(e => e.proposal_delivery_date).HasColumnType("datetime");
            entity.Property(e => e.requestor)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.required_date).HasColumnType("datetime");
            entity.Property(e => e.resolution_contact_date).HasColumnType("datetime");
            entity.Property(e => e.resolution_contact_person)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.resolved_date).HasColumnType("datetime");
            entity.Property(e => e.scheduled_UAT_start_date).HasColumnType("datetime");
            entity.Property(e => e.scheduled_deployment_date).HasColumnType("datetime");
            entity.Property(e => e.short_description)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ticket1>(entity =>
        {
            entity.HasKey(e => e.ticket_id).HasName("PK__ticket__D596F96B30977BA0");

            entity.ToTable("ticket", tb => tb.HasTrigger("SetDisplayName"));

            entity.HasIndex(e => e.customer_ticket, "IX_Ticket_CustomerTicket");

            entity.HasIndex(e => e.project_number, "IX_Ticket_ProjectNumber");

            entity.HasIndex(e => e.SRCA_ticket_number, "IX_Ticket_SrcaTicketNumber");

            entity.HasIndex(e => new { e.application_id, e.department_id, e.ticket_type_id }, "IX_ticket_inquiry_dimensions");

            entity.Property(e => e.ticket_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.SRCA_ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.carb_due_date).HasColumnType("datetime");
            entity.Property(e => e.closed_date).HasColumnType("datetime");
            entity.Property(e => e.created_date).HasColumnType("datetime");
            entity.Property(e => e.customer_ticket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.implementation_date).HasColumnType("datetime");
            entity.Property(e => e.long_description).HasColumnType("text");
            entity.Property(e => e.modified_date).HasColumnType("datetime");
            entity.Property(e => e.project_end_date).HasColumnType("datetime");
            entity.Property(e => e.project_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.project_start_date).HasColumnType("datetime");
            entity.Property(e => e.proposal_delivery_date).HasColumnType("datetime");
            entity.Property(e => e.requestor)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.required_date).HasColumnType("datetime");
            entity.Property(e => e.resolution_contact_date).HasColumnType("datetime");
            entity.Property(e => e.resolution_contact_person)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.resolved_date).HasColumnType("datetime");
            entity.Property(e => e.scheduled_UAT_start_date).HasColumnType("datetime");
            entity.Property(e => e.scheduled_deployment_date).HasColumnType("datetime");
            entity.Property(e => e.short_description)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.activity).WithMany(p => p.ticket1s)
                .HasForeignKey(d => d.activity_id)
                .HasConstraintName("FK__ticket__activity__3E1D39E1");

            entity.HasOne(d => d.application).WithMany(p => p.ticket1s)
                .HasForeignKey(d => d.application_id)
                .HasConstraintName("FK__ticket__applicat__3F115E1A");

            entity.HasOne(d => d.closed_byNavigation).WithMany(p => p.ticket1closed_byNavigations)
                .HasForeignKey(d => d.closed_by)
                .HasConstraintName("FK__ticket__closed_b__41EDCAC5");

            entity.HasOne(d => d.department).WithMany(p => p.ticket1s)
                .HasForeignKey(d => d.department_id)
                .HasConstraintName("FK__ticket__departme__3B40CD36");

            entity.HasOne(d => d.hold_reason).WithMany(p => p.ticket1s)
                .HasForeignKey(d => d.hold_reason_id)
                .HasConstraintName("FK__ticket__hold_rea__3D2915A8");

            entity.HasOne(d => d.modified_byNavigation).WithMany(p => p.ticket1modified_byNavigations)
                .HasForeignKey(d => d.modified_by)
                .HasConstraintName("FK__ticket__modified__42E1EEFE");

            entity.HasOne(d => d.priority).WithMany(p => p.ticket1s)
                .HasForeignKey(d => d.priority_id)
                .HasConstraintName("FK__ticket__priority__395884C4");

            entity.HasOne(d => d.project_status).WithMany(p => p.ticket1s)
                .HasForeignKey(d => d.project_status_id)
                .HasConstraintName("FK__ticket__project___40058253");

            entity.HasOne(d => d.requirements_met).WithMany(p => p.ticket1s)
                .HasForeignKey(d => d.requirements_met_id)
                .HasConstraintName("FK__ticket__requirem__63A3C44B");

            entity.HasOne(d => d.resolution_contact_method).WithMany(p => p.ticket1s)
                .HasForeignKey(d => d.resolution_contact_method_id)
                .HasConstraintName("FK__ticket__resoluti__40F9A68C");

            entity.HasOne(d => d.ticket_status).WithMany(p => p.ticket1s)
                .HasForeignKey(d => d.ticket_status_id)
                .HasConstraintName("FK__ticket__ticket_s__3C34F16F");

            entity.HasOne(d => d.ticket_type).WithMany(p => p.ticket1s)
                .HasForeignKey(d => d.ticket_type_id)
                .HasConstraintName("FK__ticket__ticket_t__3A4CA8FD");
        });

        modelBuilder.Entity<ticket_status>(entity =>
        {
            entity.HasKey(e => e.ticket_status_id).HasName("PK__ticket_s__FB188BC1B73EB89F");

            entity.ToTable("ticket_status");

            entity.Property(e => e.ticket_status_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ticket_type>(entity =>
        {
            entity.HasKey(e => e.ticket_type_id).HasName("PK__ticket_t__9531B7D151DC5266");

            entity.ToTable("ticket_type");

            entity.Property(e => e.ticket_type_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<time>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("time", "conv");

            entity.HasIndex(e => new { e.TSD_Call_ID, e.TSD_Task_ID, e.TSH_Client_ID }, "x2_time");

            entity.Property(e => e.TSD_ACTIVITY_ID)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TSD_BILLING_ACTION)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TSD_Comment)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.TSD_DateEntered).HasColumnType("datetime");
            entity.Property(e => e.TSD_DateMod).HasColumnType("datetime");
            entity.Property(e => e.TSD_EMPLID)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TSD_EnteredBy)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TSD_LastModifBy)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TSD_PROJECT_ID)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TSH_Client_ID)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TSH_Date).HasColumnType("datetime");
            entity.Property(e => e.ts_comment)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.ts_date).HasColumnType("datetime");
            entity.Property(e => e.ts_entered_date).HasColumnType("datetime");
            entity.Property(e => e.ts_updated_date).HasColumnType("datetime");
        });

        modelBuilder.Entity<time1>(entity =>
        {
            entity.HasKey(e => e.time_id).HasName("PK__time__0FB76BB9611577A4");

            entity.ToTable("time");

            entity.HasIndex(e => new { e.task_id, e.leave_type_id, e.ts_date }, "IX_time_inquiry_filters");

            entity.HasIndex(e => new { e.member_id, e.ts_date }, "IX_time_member_id_ts_date");

            entity.HasIndex(e => new { e.task_id, e.ts_date }, "IX_time_task_id_ts_date");

            entity.Property(e => e.time_id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ts_comment)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.ts_date).HasColumnType("datetime");
            entity.Property(e => e.ts_entered_date).HasColumnType("datetime");
            entity.Property(e => e.ts_updated_date).HasColumnType("datetime");

            entity.HasOne(d => d.leave_type).WithMany(p => p.time1s)
                .HasForeignKey(d => d.leave_type_id)
                .HasConstraintName("FK_time_leave_type");

            entity.HasOne(d => d.member).WithMany(p => p.time1members).HasForeignKey(d => d.member_id);

            entity.HasOne(d => d.task).WithMany(p => p.time1s)
                .HasForeignKey(d => d.task_id)
                .HasConstraintName("FK__time__task_id__531856C7");

            entity.HasOne(d => d.ts_entered_byNavigation).WithMany(p => p.time1ts_entered_byNavigations)
                .HasForeignKey(d => d.ts_entered_by)
                .HasConstraintName("FK__time__ts_entered__7B7B4DDC");

            entity.HasOne(d => d.ts_updated_byNavigation).WithMany(p => p.time1ts_updated_byNavigations)
                .HasForeignKey(d => d.ts_updated_by)
                .HasConstraintName("FK__time__ts_updated__540C7B00");
        });

        modelBuilder.Entity<v2_time>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v2_time");

            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TSD_ACTIVITY_ID)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TSD_BILLING_ACTION)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TSD_PROJECT_ID)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TSH_Client_ID)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TSH_Date).HasColumnType("datetime");
            entity.Property(e => e.c2_num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.task_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_desc)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ts_comment)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ts_date).HasColumnType("datetime");
            entity.Property(e => e.ts_hours).HasColumnType("numeric(8, 2)");
            entity.Property(e => e.ts_updated_date).HasColumnType("datetime");
        });

        modelBuilder.Entity<v_CAUT>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_CAUT");

            entity.Property(e => e.CAUT_auth_by)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CAUT_comment)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.CAUT_date).HasColumnType("datetime");
            entity.Property(e => e.CAUT_reason)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ticket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_status)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_CAUT_max>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_CAUT_max");

            entity.Property(e => e.CAUT_date).HasColumnType("datetime");
            entity.Property(e => e.ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_LMT_eligible_ticket>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_LMT_eligible_tickets");

            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.project_end_date).HasColumnType("datetime");
            entity.Property(e => e.project_start_date).HasColumnType("datetime");
            entity.Property(e => e.short_description)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_LMT_project>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_LMT_project");

            entity.Property(e => e.LMT_project_name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LMT_status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.end_date).HasColumnType("datetime");
            entity.Property(e => e.project_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.start_date).HasColumnType("datetime");
        });

        modelBuilder.Entity<v_activity>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_activity");

            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_billing_action)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_allocation>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_allocation");

            entity.Property(e => e.LMT_project_status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.allocation_end_date).HasColumnType("datetime");
            entity.Property(e => e.allocation_start_date).HasColumnType("datetime");
            entity.Property(e => e.member_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.project_name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.project_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.role)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_am_project>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_am_project");

            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.project_manager)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.project_name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.project_status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.project_type)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_application>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_application");

            entity.Property(e => e.application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.application_num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.application_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_assignee>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_assignees");

            entity.Property(e => e.assignees)
                .HasMaxLength(8000)
                .IsUnicode(false);
            entity.Property(e => e.ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_assignment>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_assignment");

            entity.Property(e => e.member)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.project)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.role)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_assignment_billing_info>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_assignment_billing_info");

            entity.Property(e => e.BillingAction)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_Code)
                .HasMaxLength(63)
                .IsUnicode(false);
            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_assignment_creation_info>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_assignment_creation_info");

            entity.Property(e => e.BillingAction)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_Code)
                .HasMaxLength(63)
                .IsUnicode(false);
            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_cal_month>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_cal_month");

            entity.Property(e => e.calendar_month)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_cgi_month>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_cgi_month");

            entity.Property(e => e.cgi_month)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_comment_descr>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_comment_descr");

            entity.Property(e => e.comment_date).HasColumnType("datetime");
            entity.Property(e => e.comment_text).IsUnicode(false);
            entity.Property(e => e.comment_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_comment_soln>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_comment_soln");

            entity.Property(e => e.comment_date).HasColumnType("datetime");
            entity.Property(e => e.comment_text).IsUnicode(false);
            entity.Property(e => e.comment_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_department>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_department");

            entity.Property(e => e.customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.short_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_forecast>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_forecast");

            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.actual_day)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.actual_month)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.actual_year)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.calendar_month)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.calendar_month_name)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.calendar_month_shortname)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.cgi_month)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.cgi_month_long)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.cgi_month_name)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.cgi_month_shortname)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.cgi_week)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.cgi_week_friendly)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.cgi_year)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.city_month)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.city_month_long)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.city_week_friendly)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.city_year)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.day_of_week_name)
                .HasMaxLength(9)
                .IsUnicode(false);
            entity.Property(e => e.day_of_week_shortname)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.holiday_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.project_name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.project_status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.project_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.role)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_inquiry>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_inquiry");

            entity.Property(e => e.PSA_description)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_project_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.billing_action)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer_application_num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer_ticket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.short_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.task_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.task_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.time_type)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.ts_comment)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ts_date).HasColumnType("datetime");
            entity.Property(e => e.ts_hours).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<v_member_customer_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_member_customer_xref");

            entity.Property(e => e.customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_member_department_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_member_department_xref");

            entity.Property(e => e.department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.member)
                .HasMaxLength(60)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_pool_application_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_pool_application_xref");

            entity.Property(e => e.application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.pool)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_pool_member_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_pool_member_xref");

            entity.Property(e => e.member)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.pool)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_pool_ticket>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_pool_tickets");

            entity.Property(e => e.application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.created_date).HasColumnType("datetime");
            entity.Property(e => e.customer_application_num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.pool)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.short_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_type)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_security>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_security");

            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.permission)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.security_role)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_task>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_task");

            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.customer_application_num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.task_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.task_status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.task_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_status)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_ticket>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ticket");

            entity.Property(e => e.PSA_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.SRCA_ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.carb_due_date).HasColumnType("datetime");
            entity.Property(e => e.closed_by_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.closed_date).HasColumnType("datetime");
            entity.Property(e => e.created_date).HasColumnType("datetime");
            entity.Property(e => e.customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer_application_num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer_ticket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.hold_reason)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.implementation_date).HasColumnType("datetime");
            entity.Property(e => e.modified_by_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.modified_date).HasColumnType("datetime");
            entity.Property(e => e.priority)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.project_end_date).HasColumnType("datetime");
            entity.Property(e => e.project_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.project_start_date).HasColumnType("datetime");
            entity.Property(e => e.proposal_delivery_date).HasColumnType("datetime");
            entity.Property(e => e.requestor)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.required_date).HasColumnType("datetime");
            entity.Property(e => e.resolution_contact_date).HasColumnType("datetime");
            entity.Property(e => e.resolution_contact_method)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.resolution_contact_person)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.resolved_date).HasColumnType("datetime");
            entity.Property(e => e.scheduled_UAT_start_date).HasColumnType("datetime");
            entity.Property(e => e.scheduled_deployment_date).HasColumnType("datetime");
            entity.Property(e => e.short_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_type)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_ticket_dept>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ticket_dept");

            entity.Property(e => e.application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.created_date).HasColumnType("datetime");
            entity.Property(e => e.customer_application_num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.short_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_type)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<v_time>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_time");

            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_project_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.billing_action)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer_application_num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer_ticket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.short_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.task_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.task_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ts_comment)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ts_date).HasColumnType("datetime");
            entity.Property(e => e.ts_updated_date).HasColumnType("datetime");
        });

        modelBuilder.Entity<v_time_all>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_time_all");

            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_project_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.billing_action)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer_application_num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer_ticket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.short_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.task_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.task_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.time_type)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.ts_comment)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ts_date).HasColumnType("datetime");
            entity.Property(e => e.ts_entered_date).HasColumnType("datetime");
            entity.Property(e => e.ts_updated_date).HasColumnType("datetime");
        });

        modelBuilder.Entity<v_week>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_week");

            entity.Property(e => e.cgi_month)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.cgi_week)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_CAUT>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_CAUT");

            entity.Property(e => e.CAUT_auth_by)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CAUT_comment)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.CAUT_date).HasColumnType("datetime");
            entity.Property(e => e.CAUT_reason)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ticket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_status)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_LMT_project>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_LMT_project");

            entity.Property(e => e.LMT_project_name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LMT_status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.end_date).HasColumnType("datetime");
            entity.Property(e => e.project_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.start_date).HasColumnType("datetime");
        });

        modelBuilder.Entity<va_activity>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_activity");

            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_billing_action)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_am_project>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_am_project");

            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.project_manager)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.project_name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.project_status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.project_type)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_application>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_application");

            entity.Property(e => e.application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.application_num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.application_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_assignee>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_assignees");

            entity.Property(e => e.assignees)
                .HasMaxLength(8000)
                .IsUnicode(false);
            entity.Property(e => e.ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_assignment>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_assignment");

            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.project_name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.project_status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.project_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.role)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_customer>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_customer");

            entity.Property(e => e.customer)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_department>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_department");

            entity.Property(e => e.customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.short_name)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_member>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_member");

            entity.Property(e => e.enterprise_id)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_PSA_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.member_email)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.member_first_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_last_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_short_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_tax_location)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_member_customer_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_member_customer_xref");

            entity.Property(e => e.customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_member_department_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_member_department_xref");

            entity.Property(e => e.department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.member)
                .HasMaxLength(60)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_pool_application_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_pool_application_xref");

            entity.Property(e => e.application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.pool)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_pool_member_xref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_pool_member_xref");

            entity.Property(e => e.member)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.pool)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_task>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_task");

            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.customer_application_num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.task_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.task_status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.task_type)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_status)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_ticket>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_ticket");

            entity.Property(e => e.PSA_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.SRCA_ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.carb_due_date).HasColumnType("datetime");
            entity.Property(e => e.closed_by_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.closed_date).HasColumnType("datetime");
            entity.Property(e => e.created_date).HasColumnType("datetime");
            entity.Property(e => e.customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer_application_num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer_ticket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.display_name)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.hold_reason)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.implementation_date).HasColumnType("datetime");
            entity.Property(e => e.modified_by_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.modified_date).HasColumnType("datetime");
            entity.Property(e => e.priority)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.project_end_date).HasColumnType("datetime");
            entity.Property(e => e.project_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.project_start_date).HasColumnType("datetime");
            entity.Property(e => e.proposal_delivery_date).HasColumnType("datetime");
            entity.Property(e => e.requestor)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.required_date).HasColumnType("datetime");
            entity.Property(e => e.resolution_contact_date).HasColumnType("datetime");
            entity.Property(e => e.resolution_contact_person)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.resolved_date).HasColumnType("datetime");
            entity.Property(e => e.scheduled_UAT_start_date).HasColumnType("datetime");
            entity.Property(e => e.scheduled_deployment_date).HasColumnType("datetime");
            entity.Property(e => e.short_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_type)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<va_ticket_task>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_ticket_task");

            entity.Property(e => e.PSA_activity_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PSA_project_code)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.billing_action)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.member_display_name)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.short_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.task_description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ticket_number)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ticket_status)
                .HasMaxLength(30)
                .IsUnicode(false);
        });
        modelBuilder.HasSequence("week_seq");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
