using CgiEnterprise.Infrastructure.Data.Entities.Dbo;
using Microsoft.EntityFrameworkCore;
using Task = CgiEnterprise.Infrastructure.Data.Entities.Dbo.Task;
using TaskStatus = CgiEnterprise.Infrastructure.Data.Entities.Dbo.TaskStatus;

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

    public virtual DbSet<Caut> CauTs { get; set; }

    public virtual DbSet<Caut1> CauTs1 { get; set; }

    public virtual DbSet<CautReason> CautReasons { get; set; }

    public virtual DbSet<ClaimCatalog> ClaimCatalogs { get; set; }

    public virtual DbSet<FkModificationLog> FkModificationLogs { get; set; }

    public virtual DbSet<Psa> PsAs { get; set; }

    public virtual DbSet<PsaBillingAction> PsaBillingActions { get; set; }

    public virtual DbSet<PsaLockOverride> PsaLockOverrides { get; set; }

    public virtual DbSet<TicketChangeHistory> TicketChangeHistories { get; set; }

    public virtual DbSet<TicketHistoryChangeTypeLkp> TicketHistoryChangeTypeLkps { get; set; }

    public virtual DbSet<TicketHistoryEntityTypeLkp> TicketHistoryEntityTypeLkps { get; set; }

    public virtual DbSet<Activity> Activities { get; set; }

    public virtual DbSet<Activity1> Activities1 { get; set; }

    public virtual DbSet<Entities.Dbo.Application> Applications { get; set; }

    public virtual DbSet<Application1> Applications1 { get; set; }

    public virtual DbSet<ApplicationType> ApplicationTypes { get; set; }

    public virtual DbSet<Attachment> Attachments { get; set; }

    public virtual DbSet<BugAttachment> BugAttachments { get; set; }

    public virtual DbSet<BugReport> BugReports { get; set; }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<Comment1> Comments1 { get; set; }

    public virtual DbSet<CommentSyncQueue> CommentSyncQueues { get; set; }

    public virtual DbSet<CommentType> CommentTypes { get; set; }

    public virtual DbSet<CommentVersion> CommentVersions { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<EmailPreference> EmailPreferences { get; set; }

    public virtual DbSet<EmailType> EmailTypes { get; set; }

    public virtual DbSet<HoldReason> HoldReasons { get; set; }

    public virtual DbSet<InquiryTemplate> InquiryTemplates { get; set; }

    public virtual DbSet<Leave> Leaves { get; set; }

    public virtual DbSet<Leave1> Leaves1 { get; set; }

    public virtual DbSet<LeaveType> LeaveTypes { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<Member1> Members1 { get; set; }

    public virtual DbSet<MemberCustomerXref> MemberCustomerXrefs { get; set; }

    public virtual DbSet<MemberDepartmentXref> MemberDepartmentXrefs { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Pool> Pools { get; set; }

    public virtual DbSet<PoolApplicationXref> PoolApplicationXrefs { get; set; }

    public virtual DbSet<PoolMemberXref> PoolMemberXrefs { get; set; }

    public virtual DbSet<Priority> Priorities { get; set; }

    public virtual DbSet<ProjectStatus> ProjectStatuses { get; set; }

    public virtual DbSet<ProjectStatus1> ProjectStatuses1 { get; set; }

    public virtual DbSet<RequirementsMetScore> RequirementsMetScores { get; set; }

    public virtual DbSet<ResolutionContactMethod> ResolutionContactMethods { get; set; }

    public virtual DbSet<SecurityRole> SecurityRoles { get; set; }

    public virtual DbSet<SecurityRoleMemberXref> SecurityRoleMemberXrefs { get; set; }

    public virtual DbSet<SecurityRolePermissionXref> SecurityRolePermissionXrefs { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<SwivelChangeDetail> SwivelChangeDetails { get; set; }

    public virtual DbSet<SwivelUpdate> SwivelUpdates { get; set; }

    public virtual DbSet<Tag> Tags { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<Task1> Tasks1 { get; set; }

    public virtual DbSet<TaskStatus> TaskStatuses { get; set; }

    public virtual DbSet<TaskType> TaskTypes { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    public virtual DbSet<Ticket1> Tickets1 { get; set; }

    public virtual DbSet<TicketStatus> TicketStatuses { get; set; }

    public virtual DbSet<TicketType> TicketTypes { get; set; }

    public virtual DbSet<Time> Times { get; set; }

    public virtual DbSet<Time1> Times1 { get; set; }

    public virtual DbSet<V2Time> V2Times { get; set; }

    public virtual DbSet<VCaut> VCauTs { get; set; }

    public virtual DbSet<VCautMax> VCautMaxes { get; set; }

    public virtual DbSet<VLmtEligibleTicket> VLmtEligibleTickets { get; set; }

    public virtual DbSet<VLmtProject> VLmtProjects { get; set; }

    public virtual DbSet<VActivity> VActivities { get; set; }

    public virtual DbSet<VAllocation> VAllocations { get; set; }

    public virtual DbSet<VAmProject> VAmProjects { get; set; }

    public virtual DbSet<VApplication> VApplications { get; set; }

    public virtual DbSet<VAssignee> VAssignees { get; set; }

    public virtual DbSet<VAssignment> VAssignments { get; set; }

    public virtual DbSet<VAssignmentBillingInfo> VAssignmentBillingInfos { get; set; }

    public virtual DbSet<VAssignmentCreationInfo> VAssignmentCreationInfos { get; set; }

    public virtual DbSet<VCalMonth> VCalMonths { get; set; }

    public virtual DbSet<VCgiMonth> VCgiMonths { get; set; }

    public virtual DbSet<VCommentDescr> VCommentDescrs { get; set; }

    public virtual DbSet<VCommentSoln> VCommentSolns { get; set; }

    public virtual DbSet<VDepartment> VDepartments { get; set; }

    public virtual DbSet<VForecast> VForecasts { get; set; }

    public virtual DbSet<VInquiry> VInquiries { get; set; }

    public virtual DbSet<VMemberCustomerXref> VMemberCustomerXrefs { get; set; }

    public virtual DbSet<VMemberDepartmentXref> VMemberDepartmentXrefs { get; set; }

    public virtual DbSet<VPoolApplicationXref> VPoolApplicationXrefs { get; set; }

    public virtual DbSet<VPoolMemberXref> VPoolMemberXrefs { get; set; }

    public virtual DbSet<VPoolTicket> VPoolTickets { get; set; }

    public virtual DbSet<VSecurity> VSecurities { get; set; }

    public virtual DbSet<VTask> VTasks { get; set; }

    public virtual DbSet<VTicket> VTickets { get; set; }

    public virtual DbSet<VTicketDept> VTicketDepts { get; set; }

    public virtual DbSet<VTime> VTimes { get; set; }

    public virtual DbSet<VTimeAll> VTimeAlls { get; set; }

    public virtual DbSet<VWeek> VWeeks { get; set; }

    public virtual DbSet<VaCaut> VaCauTs { get; set; }

    public virtual DbSet<VaLmtProject> VaLmtProjects { get; set; }

    public virtual DbSet<VaActivity> VaActivities { get; set; }

    public virtual DbSet<VaAmProject> VaAmProjects { get; set; }

    public virtual DbSet<VaApplication> VaApplications { get; set; }

    public virtual DbSet<VaAssignee> VaAssignees { get; set; }

    public virtual DbSet<VaAssignment> VaAssignments { get; set; }

    public virtual DbSet<VaCustomer> VaCustomers { get; set; }

    public virtual DbSet<VaDepartment> VaDepartments { get; set; }

    public virtual DbSet<VaMember> VaMembers { get; set; }

    public virtual DbSet<VaMemberCustomerXref> VaMemberCustomerXrefs { get; set; }

    public virtual DbSet<VaMemberDepartmentXref> VaMemberDepartmentXrefs { get; set; }

    public virtual DbSet<VaPoolApplicationXref> VaPoolApplicationXrefs { get; set; }

    public virtual DbSet<VaPoolMemberXref> VaPoolMemberXrefs { get; set; }

    public virtual DbSet<VaTask> VaTasks { get; set; }

    public virtual DbSet<VaTicket> VaTickets { get; set; }

    public virtual DbSet<VaTicketTask> VaTicketTasks { get; set; }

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

        modelBuilder.Entity<Caut>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CAUT", "conv");

            entity.Property(e => e.CautAuthBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CautComment)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.CautDate).HasColumnType("datetime");
            entity.Property(e => e.CudAgreedUponTimeframe).HasColumnType("datetime");
        });

        modelBuilder.Entity<Caut1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CAUT");

            entity.HasIndex(e => e.TicketId, "IX_CAUT_ticket_id");

            entity.Property(e => e.CautAuthBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CautComment)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.CautDate).HasColumnType("datetime");
            entity.Property(e => e.CautGrantedDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedByUserId).HasMaxLength(450);
            entity.Property(e => e.LastModifiedBy).HasMaxLength(128);
            entity.Property(e => e.LastModifiedByUserId).HasMaxLength(450);
        });

        modelBuilder.Entity<CautReason>(entity =>
        {
            entity.HasKey(e => e.CautReasonId).HasName("PK__CAUT_rea__917B7F1FBD91EE4A");

            entity.ToTable("CAUT_reason");

            entity.Property(e => e.CautReasonId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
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

        modelBuilder.Entity<FkModificationLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__FKModifi__5E548648EEC85B65");

            entity.ToTable("FKModificationLog");

            entity.Property(e => e.RunAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.FkName).HasMaxLength(128);
            entity.Property(e => e.Note).HasMaxLength(4000);
            entity.Property(e => e.ParentSchema).HasMaxLength(128);
            entity.Property(e => e.ParentTable).HasMaxLength(128);
        });

        modelBuilder.Entity<Psa>(entity =>
        {
            entity.HasKey(e => e.PsaId).HasName("PK__PSA__02D8ACDCCC846426");

            entity.ToTable("PSA");

            entity.Property(e => e.PsaId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.PsaProjectCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.Customer).WithMany(p => p.PsAs)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__PSA__customer_id__5AEE82B9");
        });

        modelBuilder.Entity<PsaBillingAction>(entity =>
        {
            entity.HasKey(e => e.PsaBillingActionId).HasName("PK__PSA_bill__01A14B8153BE30A6");

            entity.ToTable("PSA_billing_action");

            entity.Property(e => e.PsaBillingActionId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PsaLockOverride>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PSA_lock_override");

            entity.HasIndex(e => new { PSA_ID = e.PsaId, member_id = e.MemberId }, "NonClusteredIndex-20250310-154745").IsUnique();

            entity.Property(e => e.UnlockEndDate).HasColumnType("datetime");
            entity.Property(e => e.UnlockStartDate).HasColumnType("datetime");

            entity.HasOne(d => d.Psa).WithMany()
                .HasForeignKey(d => d.PsaId)
                .HasConstraintName("FK__PSA_lock___PSA_I__1F63A897");

            entity.HasOne(d => d.Member).WithMany()
                .HasForeignKey(d => d.MemberId)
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

        modelBuilder.Entity<Activity>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("activity", "conv");

            entity.Property(e => e.LangText)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Activity1>(entity =>
        {
            entity.HasKey(e => e.ActivityId).HasName("PK__activity__482FBD637F5B69FE");

            entity.ToTable("activity");

            entity.Property(e => e.ActivityId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.PsaBillingAction).WithMany(p => p.Activity1S)
                .HasForeignKey(d => d.PsaBillingActionId)
                .HasConstraintName("FK__activity__PSA_bi__5FB337D6");

            entity.HasOne(d => d.Psa).WithMany(p => p.Activity1S)
                .HasForeignKey(d => d.PsaId)
                .HasConstraintName("FK__activity__PSA_id__5EBF139D");
        });

        modelBuilder.Entity<Entities.Dbo.Application>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("application", "conv");

            entity.Property(e => e.CustomerApplicationNumber)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.DisplayName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.IvProdDataText)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Application1>(entity =>
        {
            entity.HasKey(e => e.ApplicationId).HasName("PK__applicat__3BCBDCF28BD46A6F");

            entity.ToTable("application");

            entity.Property(e => e.ApplicationId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CustomerApplicationNum)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DisplayName)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.ApplicationType).WithMany(p => p.Application1S)
                .HasForeignKey(d => d.ApplicationTypeId)
                .HasConstraintName("FK__applicati__appli__6383C8BA");

            entity.HasOne(d => d.Customer).WithMany(p => p.Application1S)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__applicati__custo__6477ECF3");
        });

        modelBuilder.Entity<ApplicationType>(entity =>
        {
            entity.HasKey(e => e.ApplicationTypeId).HasName("PK__applicat__95BE6E3AD86B003A");

            entity.ToTable("application_type");

            entity.Property(e => e.ApplicationTypeId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Attachment>(entity =>
        {
            entity.HasKey(e => e.AttachmentId);

            entity.Property(e => e.AttachmentId).ValueGeneratedNever();
            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.FileType).HasMaxLength(16);
            entity.Property(e => e.UploadedBy).HasMaxLength(255);
        });

        modelBuilder.Entity<BugAttachment>(entity =>
        {
            entity.HasKey(e => e.AttachmentId);

            entity.ToTable("bug_attachment");

            entity.HasIndex(e => e.BugReportId, "IX_bug_attachment_bug_report_id");

            entity.HasIndex(e => new { bug_report_id = e.BugReportId, stored_file_name = e.StoredFileName }, "IX_bug_attachment_bug_report_id_stored_file_name").IsUnique();

            entity.Property(e => e.AttachmentId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.ContentType).HasMaxLength(127);
            entity.Property(e => e.FileName).HasMaxLength(260);
            entity.Property(e => e.RelativePath).HasMaxLength(400);
            entity.Property(e => e.StoredFileName).HasMaxLength(260);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.UploadedBy).HasMaxLength(100);

            entity.HasOne(d => d.BugReport).WithMany(p => p.BugAttachments).HasForeignKey(d => d.BugReportId);
        });

        modelBuilder.Entity<BugReport>(entity =>
        {
            entity.HasKey(e => e.BugReportId);

            entity.ToTable("bug_report");

            entity.HasIndex(e => new { module = e.Module, created_at = e.CreatedAt }, "IX_bug_report_module_created_at");

            entity.HasIndex(e => e.Status, "IX_bug_report_status");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.Module).HasMaxLength(100);
            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("comment", "conv");

            entity.Property(e => e.SourceField)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CommentText).IsUnicode(false);
            entity.Property(e => e.CommentTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<Comment1>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("PK__comment__E7957687A7A7F7D9");

            entity.ToTable("comment");

            entity.HasIndex(e => new { ticket_id = e.TicketId, comment_type_id = e.CommentTypeId }, "IX_Comment_TicketId_CommentTypeId");

            entity.Property(e => e.CommentId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Internal).HasColumnName("internal");
            entity.Property(e => e.CommentCreated).HasColumnType("datetime");
            entity.Property(e => e.CommentModified).HasColumnType("datetime");
            entity.Property(e => e.CommentText).IsUnicode(false);
            entity.Property(e => e.CreatedBy).HasMaxLength(450);
            entity.Property(e => e.LockedAt).HasColumnType("datetime");
            entity.Property(e => e.LockedBy).HasMaxLength(450);
            entity.Property(e => e.ModifiedBy).HasMaxLength(450);

            entity.HasOne(d => d.CommentType).WithMany(p => p.Comment1S)
                .HasForeignKey(d => d.CommentTypeId)
                .HasConstraintName("FK__comment__comment__6442E2C9");

            entity.HasOne(d => d.Ticket).WithMany(p => p.Comment1S)
                .HasForeignKey(d => d.TicketId)
                .HasConstraintName("FK__comment__ticket___634EBE90");
        });

        modelBuilder.Entity<CommentSyncQueue>(entity =>
        {
            entity.HasKey(e => e.QueueId).HasName("PK__comment_sync_queue__XXXXXXXX");

            entity.ToTable("comment_sync_queue");

            entity.HasIndex(e => e.CommentVersionId, "UQ_comment_sync_queue_version_id").IsUnique();

            entity.Property(e => e.QueueId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.ExternalReferenceId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ProcessedAt).HasColumnType("datetime");
            entity.Property(e => e.SyncStatus)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.CommentVersion).WithOne(p => p.CommentSyncQueue)
                .HasForeignKey<CommentSyncQueue>(d => d.CommentVersionId)
                .HasConstraintName("FK__comment_sync_queue__comment_version_id");
        });

        modelBuilder.Entity<CommentType>(entity =>
        {
            entity.HasKey(e => e.CommentTypeId).HasName("PK__comment___16379AD6914D962C");

            entity.ToTable("comment_type");

            entity.Property(e => e.CommentTypeId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CommentVersion>(entity =>
        {
            entity.HasKey(e => e.CommentVersionId).HasName("PK__comment_version__XXXXXXXX");

            entity.ToTable("comment_version");

            entity.HasIndex(e => new { comment_id = e.CommentId, version_number = e.VersionNumber }, "UX_comment_version").IsUnique();

            entity.Property(e => e.CommentVersionId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CommentText).IsUnicode(false);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(450);
            entity.Property(e => e.EditReason)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.Comment).WithMany(p => p.CommentVersions)
                .HasForeignKey(d => d.CommentId)
                .HasConstraintName("FK__comment_version__comment_id");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__customer__CD65CB8542C2CAE5");

            entity.ToTable("customer");

            entity.Property(e => e.CustomerId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__departme__C22324221CCAE33E");

            entity.ToTable("department");

            entity.Property(e => e.DepartmentId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ShortName)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.Customer).WithMany(p => p.Departments)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__departmen__custo__32AB8735");

            entity.HasOne(d => d.Pool).WithMany(p => p.Departments)
                .HasForeignKey(d => d.PoolId)
                .HasConstraintName("FK__departmen__pool___3E923B2D");
        });

        modelBuilder.Entity<EmailPreference>(entity =>
        {
            entity.HasKey(e => e.PrefId).HasName("PK__email_pr__F94C4B3DB9D641F6");

            entity.ToTable("email_preference");

            entity.Property(e => e.PrefId).ValueGeneratedNever();

            entity.HasOne(d => d.EmailType).WithMany(p => p.EmailPreferences)
                .HasForeignKey(d => d.EmailTypeId)
                .HasConstraintName("FK__email_pre__email__07CC1628");

            entity.HasOne(d => d.Member).WithMany(p => p.EmailPreferences)
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("FK__email_pre__membe__06D7F1EF");
        });

        modelBuilder.Entity<EmailType>(entity =>
        {
            entity.HasKey(e => e.EmailTypeId).HasName("PK__email_ty__67515117BE046ABA");

            entity.ToTable("email_type");

            entity.Property(e => e.EmailTypeId).ValueGeneratedNever();
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<HoldReason>(entity =>
        {
            entity.HasKey(e => e.HoldReasonId).HasName("PK__hold_rea__95CDB4FF487A8370");

            entity.ToTable("hold_reason");

            entity.Property(e => e.HoldReasonId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<InquiryTemplate>(entity =>
        {
            entity.HasKey(e => e.InquiryTemplateId);

            entity.ToTable("inquiry_template");

            entity.HasIndex(e => e.Name, "UX_inquiry_template_name").IsUnique();

            entity.Property(e => e.InquiryTemplateId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedByUserId)
                .HasMaxLength(450)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedByUserId)
                .HasMaxLength(450)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Leave>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("leave", "conv");

            entity.Property(e => e.LangItemDataText)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TrcCode)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.TsdComment)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.TsdDateEntered).HasColumnType("datetime");
            entity.Property(e => e.TsdDateMod).HasColumnType("datetime");
            entity.Property(e => e.TsdEnteredBy)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TsdLastModifBy)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TshClientId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TshDate).HasColumnType("datetime");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.LeaveDisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TsComment)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.TsDate).HasColumnType("datetime");
            entity.Property(e => e.TsEnteredDate).HasColumnType("datetime");
            entity.Property(e => e.TsUpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Member).WithMany()
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("FK__leave__member_id__3B4BBA2E");

            entity.HasOne(d => d.TsEnteredByNavigation).WithMany()
                .HasForeignKey(d => d.TsEnteredBy)
                .HasConstraintName("FK__leave__ts_entere__396371BC");

            entity.HasOne(d => d.TsUpdatedByNavigation).WithMany()
                .HasForeignKey(d => d.TsUpdatedBy)
                .HasConstraintName("FK__leave__ts_update__3A5795F5");
        });

        modelBuilder.Entity<Leave1>(entity =>
        {
            entity.HasKey(e => e.LeaveId).HasName("PK__leave__743350BC92115800");

            entity.ToTable("leave");

            entity.Property(e => e.LeaveId).HasDefaultValueSql("(newid())");

            entity.HasOne(d => d.LeaveType).WithMany(p => p.Leave1S)
                .HasForeignKey(d => d.LeaveTypeId)
                .HasConstraintName("FK__leave__leave_typ__6A50C1DA");

            entity.HasOne(d => d.Member).WithMany(p => p.Leave1S)
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("FK__leave__member_id__6B44E613");
        });

        modelBuilder.Entity<LeaveType>(entity =>
        {
            entity.HasKey(e => e.LeaveTypeId).HasName("PK__leave_ty__727714D4B497E9D4");

            entity.ToTable("leave_type");

            entity.Property(e => e.LeaveTypeId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.TrcCode)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("member", "conv");

            entity.Property(e => e.ClientEMail)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ClientFirstName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ClientLastName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ClientUserName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ClientUserdef1)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.EnterpriseId)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberPsaNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.MemberEmail)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.MemberFirstName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberLastName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberShortName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberTaxLocation)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Member1>(entity =>
        {
            entity.HasKey(e => e.MemberId).HasName("PK__member__B29B8534D785325C");

            entity.ToTable("member");

            entity.Property(e => e.MemberId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.EnterpriseId)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberPsaNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.MemberEmail)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.MemberFirstName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberLastName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberShortName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberTaxLocation)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasMany(d => d.Delegates).WithMany(p => p.Members)
                .UsingEntity<Dictionary<string, object>>(
                    "member_timesheet_delegate_xref",
                    r => r.HasOne<Member1>().WithMany()
                        .HasForeignKey("delegate_id")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_member_timesheet_delegate_xref_delegate"),
                    l => l.HasOne<Member1>().WithMany()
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

            entity.HasMany(d => d.Members).WithMany(p => p.Delegates)
                .UsingEntity<Dictionary<string, object>>(
                    "member_timesheet_delegate_xref",
                    r => r.HasOne<Member1>().WithMany()
                        .HasForeignKey("member_id")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_member_timesheet_delegate_xref_member"),
                    l => l.HasOne<Member1>().WithMany()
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

        modelBuilder.Entity<MemberCustomerXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("member_customer_xref");

            entity.HasOne(d => d.Customer).WithMany()
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__member_cu__custo__6FE99F9F");

            entity.HasOne(d => d.Member).WithMany()
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("FK__member_cu__membe__6EF57B66");
        });

        modelBuilder.Entity<MemberDepartmentXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("member_department_xref");

            entity.HasOne(d => d.Department).WithMany()
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK__member_de__depar__3587F3E0");

            entity.HasOne(d => d.Member).WithMany()
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("FK__member_de__membe__3493CFA7");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.HasKey(e => e.PermissionId).HasName("PK__permissi__E5331AFAA4F8312F");

            entity.ToTable("permission");

            entity.Property(e => e.PermissionId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Pool>(entity =>
        {
            entity.HasKey(e => e.PoolId).HasName("PK__pool__E3EB750962AF264E");

            entity.ToTable("pool");

            entity.Property(e => e.PoolId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PoolApplicationXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("pool_application_xref");

            entity.HasOne(d => d.Application).WithMany()
                .HasForeignKey(d => d.ApplicationId)
                .HasConstraintName("FK__pool_appl__appli__6A30C649");

            entity.HasOne(d => d.Pool).WithMany()
                .HasForeignKey(d => d.PoolId)
                .HasConstraintName("FK__pool_appl__pool___693CA210");
        });

        modelBuilder.Entity<PoolMemberXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("pool_member_xref");

            entity.HasOne(d => d.Member).WithMany()
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("FK__pool_memb__membe__6754599E");

            entity.HasOne(d => d.Pool).WithMany()
                .HasForeignKey(d => d.PoolId)
                .HasConstraintName("FK__pool_memb__pool___66603565");
        });

        modelBuilder.Entity<Priority>(entity =>
        {
            entity.HasKey(e => e.PriorityId).HasName("PK__priority__EE32578566D80695");

            entity.ToTable("priority");

            entity.Property(e => e.PriorityId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PriorityDescr)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ProjectStatus>(entity =>
        {
            entity.HasKey(e => e.ProjectStatusId).HasName("PK__project___1932924C70C6647D");

            entity.ToTable("project_status", "am");

            entity.Property(e => e.ProjectStatusId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ProjectStatus1>(entity =>
        {
            entity.HasKey(e => e.ProjectStatusId).HasName("PK__project___1932924C2482A03D");

            entity.ToTable("project_status");

            entity.Property(e => e.ProjectStatusId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<RequirementsMetScore>(entity =>
        {
            entity.HasKey(e => e.RequirementsMetId).HasName("PK__requirem__D4AC62EE4B7CF1E5");

            entity.ToTable("requirements_met_score");

            entity.Property(e => e.RequirementsMetId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ResolutionContactMethod>(entity =>
        {
            entity.HasKey(e => e.ResolutionContactMethodId).HasName("PK__resoluti__4B6D0451A8E6C643");

            entity.ToTable("resolution_contact_method");

            entity.Property(e => e.ResolutionContactMethodId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SecurityRole>(entity =>
        {
            entity.HasKey(e => e.SecurityRoleId).HasName("PK__security__CD8D2B1842E0CB80");

            entity.ToTable("security_role");

            entity.Property(e => e.SecurityRoleId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SecurityRoleMemberXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("security_role_member_xref");

            entity.HasOne(d => d.Member).WithMany()
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("FK__security___membe__6D0D32F4");

            entity.HasOne(d => d.SecurityRole).WithMany()
                .HasForeignKey(d => d.SecurityRoleId)
                .HasConstraintName("FK__security___secur__6C190EBB");
        });

        modelBuilder.Entity<SecurityRolePermissionXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("security_role_permission_xref");

            entity.HasOne(d => d.Permission).WithMany()
                .HasForeignKey(d => d.PermissionId)
                .HasConstraintName("FK__security___permi__75A278F5");

            entity.HasOne(d => d.SecurityRole).WithMany()
                .HasForeignKey(d => d.SecurityRoleId)
                .HasConstraintName("FK__security___secur__74AE54BC");
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasKey(e => e.SettingId);

            entity.ToTable("setting");

            entity.Property(e => e.SettingId).HasDefaultValueSql("(newid())", "DF_setting_setting_id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Value)
                .HasMaxLength(250)
                .IsUnicode(false);

            entity.HasOne(d => d.Member).WithMany(p => p.Settings)
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("FK_setting_member");
        });

        modelBuilder.Entity<SwivelChangeDetail>(entity =>
        {
            entity.HasKey(e => e.ChangeId).HasName("PK__swivel_c__F4EFE5965162787D");

            entity.ToTable("swivel_change_detail");

            entity.Property(e => e.ChangeId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.ChangeType).HasMaxLength(100);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SwivelUpdate>(entity =>
        {
            entity.HasKey(e => e.SwivelId);

            entity.HasIndex(e => e.ChangeId, "IX_swivel_updates_change_id");

            entity.HasIndex(e => e.SenderId, "IX_swivel_updates_sender_id");

            entity.HasIndex(e => e.TicketId, "IX_swivel_updates_ticket_id");

            entity.HasIndex(e => e.UserId, "IX_swivel_updates_user_id");

            entity.Property(e => e.SwivelId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.AuthorizedBy).HasMaxLength(128);
            entity.Property(e => e.CautComment).HasMaxLength(250);
            entity.Property(e => e.CautReason).HasMaxLength(100);
            entity.Property(e => e.ChangeDetail).HasMaxLength(512);
            entity.Property(e => e.CreatedByUser).HasMaxLength(120);
            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.SnowId).HasMaxLength(100);
            entity.Property(e => e.UpdatedByUser).HasMaxLength(120);
            entity.Property(e => e.UpdatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.UserName).HasMaxLength(128);

            entity.HasOne(d => d.Change).WithMany(p => p.SwivelUpdates).HasForeignKey(d => d.ChangeId);

            entity.HasOne(d => d.Sender).WithMany(p => p.SwivelUpdates)
                .HasForeignKey(d => d.SenderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Ticket).WithMany(p => p.SwivelUpdates).HasForeignKey(d => d.TicketId);
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.TagId).HasName("PK__tag__4296A2B6189BEF64");

            entity.ToTable("tag");

            entity.Property(e => e.TagId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Tag1)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("tag");

            entity.HasOne(d => d.Ticket).WithMany(p => p.Tags)
                .HasForeignKey(d => d.TicketId)
                .HasConstraintName("FK__tag__ticket_id__251C81ED");
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("task", "conv");

            entity.HasIndex(e => new { Task_Call_ID = e.TaskCallId, C2_Task_ID = e.C2TaskId, Task_Client_ID = e.TaskClientId }, "x1_task");

            entity.Property(e => e.DdTitle)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DriverNavigator)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TaskClientId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TaskDateClosed).HasColumnType("datetime");
            entity.Property(e => e.TaskDateEntered).HasColumnType("datetime");
            entity.Property(e => e.CompleteDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.TaskDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Task1>(entity =>
        {
            entity.HasKey(e => e.TaskId).HasName("PK__task__0492148D127ACC5F");

            entity.ToTable("task");

            entity.HasIndex(e => e.MemberId, "IX_task_member_id");

            entity.HasIndex(e => e.TicketId, "IX_task_ticket_id");

            entity.HasIndex(e => new { ticket_id = e.TicketId, member_id = e.MemberId, application_id = e.ApplicationId }, "IX_task_ticket_member_application");

            entity.Property(e => e.TaskId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CompleteDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.TaskDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TaskDueDate).HasColumnType("datetime");

            entity.HasOne(d => d.Activity).WithMany(p => p.Task1S)
                .HasForeignKey(d => d.ActivityId)
                .HasConstraintName("FK__task__activity_i__4E53A1AA");

            entity.HasOne(d => d.Application).WithMany(p => p.Task1S)
                .HasForeignKey(d => d.ApplicationId)
                .HasConstraintName("FK__task__applicatio__4F47C5E3");

            entity.HasOne(d => d.Member).WithMany(p => p.Task1S)
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("FK__task__member_id__4B7734FF");

            entity.HasOne(d => d.TaskStatus).WithMany(p => p.Task1S)
                .HasForeignKey(d => d.TaskStatusId)
                .HasConstraintName("FK__task__task_statu__4D5F7D71");

            entity.HasOne(d => d.TaskType).WithMany(p => p.Task1S)
                .HasForeignKey(d => d.TaskTypeId)
                .HasConstraintName("FK__task__task_type___4C6B5938");

            entity.HasOne(d => d.Ticket).WithMany(p => p.Task1S)
                .HasForeignKey(d => d.TicketId)
                .HasConstraintName("FK__task__ticket_id__4A8310C6");
        });

        modelBuilder.Entity<TaskStatus>(entity =>
        {
            entity.HasKey(e => e.TaskStatusId).HasName("PK__task_sta__06509A8BECFB20D0");

            entity.ToTable("task_status");

            entity.Property(e => e.TaskStatusId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TaskType>(entity =>
        {
            entity.HasKey(e => e.TaskTypeId).HasName("PK__task_typ__F26AD3149B384CD4");

            entity.ToTable("task_type");

            entity.Property(e => e.TaskTypeId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ticket", "conv");

            entity.HasIndex(e => e.CallId, "i1_ticket_lookup");

            entity.Property(e => e.CudAcceptDate).HasColumnType("datetime");
            entity.Property(e => e.CudCabDueDate).HasColumnType("datetime");
            entity.Property(e => e.CudCompletedDate).HasColumnType("datetime");
            entity.Property(e => e.CudDateRequired).HasColumnType("datetime");
            entity.Property(e => e.CudDispatchedDate).HasColumnType("datetime");
            entity.Property(e => e.CudEnpointCaseNumber)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.CudEstimatedCost).HasColumnType("numeric(20, 8)");
            entity.Property(e => e.CudImplementationDate).HasColumnType("datetime");
            entity.Property(e => e.CudInternalReference)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.CudNonCritSched1).HasColumnType("datetime");
            entity.Property(e => e.CudNonCritSched2).HasColumnType("datetime");
            entity.Property(e => e.CudProposaldelivererydate).HasColumnType("datetime");
            entity.Property(e => e.CudResolutionDate).HasColumnType("datetime");
            entity.Property(e => e.CudResolutionName)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.CallDateCompleted).HasColumnType("datetime");
            entity.Property(e => e.CallDateEntered).HasColumnType("datetime");
            entity.Property(e => e.CallDateMod).HasColumnType("datetime");
            entity.Property(e => e.CallDatePromise).HasColumnType("datetime");
            entity.Property(e => e.CallDateScheduled).HasColumnType("datetime");
            entity.Property(e => e.CallSummary)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.CallUserdef3)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.CallUserdef6)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.SrcaTicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CarbDueDate).HasColumnType("datetime");
            entity.Property(e => e.ClosedDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustomerTicket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ImplementationDate).HasColumnType("datetime");
            entity.Property(e => e.LongDescription).HasColumnType("text");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.ProjectEndDate).HasColumnType("datetime");
            entity.Property(e => e.ProjectNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectStartDate).HasColumnType("datetime");
            entity.Property(e => e.ProposalDeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.Requestor)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.RequiredDate).HasColumnType("datetime");
            entity.Property(e => e.ResolutionContactDate).HasColumnType("datetime");
            entity.Property(e => e.ResolutionContactPerson)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.ResolvedDate).HasColumnType("datetime");
            entity.Property(e => e.ScheduledUatStartDate).HasColumnType("datetime");
            entity.Property(e => e.ScheduledDeploymentDate).HasColumnType("datetime");
            entity.Property(e => e.ShortDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Ticket1>(entity =>
        {
            entity.HasKey(e => e.TicketId).HasName("PK__ticket__D596F96B30977BA0");

            entity.ToTable("ticket", tb => tb.HasTrigger("SetDisplayName"));

            entity.HasIndex(e => e.CustomerTicket, "IX_Ticket_CustomerTicket");

            entity.HasIndex(e => e.ProjectNumber, "IX_Ticket_ProjectNumber");

            entity.HasIndex(e => e.SrcaTicketNumber, "IX_Ticket_SrcaTicketNumber");

            entity.HasIndex(e => new { application_id = e.ApplicationId, department_id = e.DepartmentId, ticket_type_id = e.TicketTypeId }, "IX_ticket_inquiry_dimensions");

            entity.Property(e => e.TicketId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.SrcaTicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CarbDueDate).HasColumnType("datetime");
            entity.Property(e => e.ClosedDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustomerTicket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ImplementationDate).HasColumnType("datetime");
            entity.Property(e => e.LongDescription).HasColumnType("text");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.ProjectEndDate).HasColumnType("datetime");
            entity.Property(e => e.ProjectNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectStartDate).HasColumnType("datetime");
            entity.Property(e => e.ProposalDeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.Requestor)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.RequiredDate).HasColumnType("datetime");
            entity.Property(e => e.ResolutionContactDate).HasColumnType("datetime");
            entity.Property(e => e.ResolutionContactPerson)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.ResolvedDate).HasColumnType("datetime");
            entity.Property(e => e.ScheduledUatStartDate).HasColumnType("datetime");
            entity.Property(e => e.ScheduledDeploymentDate).HasColumnType("datetime");
            entity.Property(e => e.ShortDescription)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Activity).WithMany(p => p.Ticket1S)
                .HasForeignKey(d => d.ActivityId)
                .HasConstraintName("FK__ticket__activity__3E1D39E1");

            entity.HasOne(d => d.Application).WithMany(p => p.Ticket1S)
                .HasForeignKey(d => d.ApplicationId)
                .HasConstraintName("FK__ticket__applicat__3F115E1A");

            entity.HasOne(d => d.ClosedByNavigation).WithMany(p => p.Ticket1ClosedByNavigations)
                .HasForeignKey(d => d.ClosedBy)
                .HasConstraintName("FK__ticket__closed_b__41EDCAC5");

            entity.HasOne(d => d.Department).WithMany(p => p.Ticket1S)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK__ticket__departme__3B40CD36");

            entity.HasOne(d => d.HoldReason).WithMany(p => p.Ticket1S)
                .HasForeignKey(d => d.HoldReasonId)
                .HasConstraintName("FK__ticket__hold_rea__3D2915A8");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.Ticket1ModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK__ticket__modified__42E1EEFE");

            entity.HasOne(d => d.Priority).WithMany(p => p.Ticket1S)
                .HasForeignKey(d => d.PriorityId)
                .HasConstraintName("FK__ticket__priority__395884C4");

            entity.HasOne(d => d.ProjectStatus).WithMany(p => p.Ticket1S)
                .HasForeignKey(d => d.ProjectStatusId)
                .HasConstraintName("FK__ticket__project___40058253");

            entity.HasOne(d => d.RequirementsMet).WithMany(p => p.Ticket1S)
                .HasForeignKey(d => d.RequirementsMetId)
                .HasConstraintName("FK__ticket__requirem__63A3C44B");

            entity.HasOne(d => d.ResolutionContactMethod).WithMany(p => p.Ticket1S)
                .HasForeignKey(d => d.ResolutionContactMethodId)
                .HasConstraintName("FK__ticket__resoluti__40F9A68C");

            entity.HasOne(d => d.TicketStatus).WithMany(p => p.Ticket1S)
                .HasForeignKey(d => d.TicketStatusId)
                .HasConstraintName("FK__ticket__ticket_s__3C34F16F");

            entity.HasOne(d => d.TicketType).WithMany(p => p.Ticket1S)
                .HasForeignKey(d => d.TicketTypeId)
                .HasConstraintName("FK__ticket__ticket_t__3A4CA8FD");
        });

        modelBuilder.Entity<TicketStatus>(entity =>
        {
            entity.HasKey(e => e.TicketStatusId).HasName("PK__ticket_s__FB188BC1B73EB89F");

            entity.ToTable("ticket_status");

            entity.Property(e => e.TicketStatusId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TicketType>(entity =>
        {
            entity.HasKey(e => e.TicketTypeId).HasName("PK__ticket_t__9531B7D151DC5266");

            entity.ToTable("ticket_type");

            entity.Property(e => e.TicketTypeId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Time>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("time", "conv");

            entity.HasIndex(e => new { TSD_Call_ID = e.TsdCallId, TSD_Task_ID = e.TsdTaskId, TSH_Client_ID = e.TshClientId }, "x2_time");

            entity.Property(e => e.TsdActivityId)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TsdBillingAction)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TsdComment)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.TsdDateEntered).HasColumnType("datetime");
            entity.Property(e => e.TsdDateMod).HasColumnType("datetime");
            entity.Property(e => e.TsdEmplid)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TsdEnteredBy)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TsdLastModifBy)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TsdProjectId)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TshClientId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TshDate).HasColumnType("datetime");
            entity.Property(e => e.TsComment)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.TsDate).HasColumnType("datetime");
            entity.Property(e => e.TsEnteredDate).HasColumnType("datetime");
            entity.Property(e => e.TsUpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Time1>(entity =>
        {
            entity.HasKey(e => e.TimeId).HasName("PK__time__0FB76BB9611577A4");

            entity.ToTable("time");

            entity.HasIndex(e => new { task_id = e.TaskId, leave_type_id = e.LeaveTypeId, ts_date = e.TsDate }, "IX_time_inquiry_filters");

            entity.HasIndex(e => new { member_id = e.MemberId, ts_date = e.TsDate }, "IX_time_member_id_ts_date");

            entity.HasIndex(e => new { task_id = e.TaskId, ts_date = e.TsDate }, "IX_time_task_id_ts_date");

            entity.Property(e => e.TimeId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.TsComment)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.TsDate).HasColumnType("datetime");
            entity.Property(e => e.TsEnteredDate).HasColumnType("datetime");
            entity.Property(e => e.TsUpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.LeaveType).WithMany(p => p.Time1S)
                .HasForeignKey(d => d.LeaveTypeId)
                .HasConstraintName("FK_time_leave_type");

            entity.HasOne(d => d.Member).WithMany(p => p.Time1Members).HasForeignKey(d => d.MemberId);

            entity.HasOne(d => d.Task).WithMany(p => p.Time1S)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("FK__time__task_id__531856C7");

            entity.HasOne(d => d.TsEnteredByNavigation).WithMany(p => p.Time1TsEnteredByNavigations)
                .HasForeignKey(d => d.TsEnteredBy)
                .HasConstraintName("FK__time__ts_entered__7B7B4DDC");

            entity.HasOne(d => d.TsUpdatedByNavigation).WithMany(p => p.Time1TsUpdatedByNavigations)
                .HasForeignKey(d => d.TsUpdatedBy)
                .HasConstraintName("FK__time__ts_updated__540C7B00");
        });

        modelBuilder.Entity<V2Time>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v2_time");

            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TsdActivityId)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TsdBillingAction)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TsdProjectId)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TshClientId)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TshDate).HasColumnType("datetime");
            entity.Property(e => e.C2Num)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.TaskType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketDesc)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TsComment)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TsDate).HasColumnType("datetime");
            entity.Property(e => e.TsHours).HasColumnType("numeric(8, 2)");
            entity.Property(e => e.TsUpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<VCaut>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_CAUT");

            entity.Property(e => e.CautAuthBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CautComment)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.CautDate).HasColumnType("datetime");
            entity.Property(e => e.CautReason)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Ticket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VCautMax>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_CAUT_max");

            entity.Property(e => e.CautDate).HasColumnType("datetime");
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VLmtEligibleTicket>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_LMT_eligible_tickets");

            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectEndDate).HasColumnType("datetime");
            entity.Property(e => e.ProjectStartDate).HasColumnType("datetime");
            entity.Property(e => e.ShortDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VLmtProject>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_LMT_project");

            entity.Property(e => e.LmtProjectName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LmtStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.ProjectType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<VActivity>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_activity");

            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaBillingAction)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VAllocation>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_allocation");

            entity.Property(e => e.LmtProjectStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.AllocationEndDate).HasColumnType("datetime");
            entity.Property(e => e.AllocationStartDate).HasColumnType("datetime");
            entity.Property(e => e.MemberName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ProjectName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ProjectType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VAmProject>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_am_project");

            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectManager)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ProjectName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ProjectStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectType)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VApplication>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_application");

            entity.Property(e => e.Application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ApplicationNum)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ApplicationType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VAssignee>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_assignees");

            entity.Property(e => e.Assignees)
                .HasMaxLength(8000)
                .IsUnicode(false);
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VAssignment>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_assignment");

            entity.Property(e => e.Member)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Project)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VAssignmentBillingInfo>(entity =>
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
            entity.Property(e => e.PsaCode)
                .HasMaxLength(63)
                .IsUnicode(false);
            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VAssignmentCreationInfo>(entity =>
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
            entity.Property(e => e.PsaCode)
                .HasMaxLength(63)
                .IsUnicode(false);
            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VCalMonth>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_cal_month");

            entity.Property(e => e.CalendarMonth)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VCgiMonth>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_cgi_month");

            entity.Property(e => e.CgiMonth)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VCommentDescr>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_comment_descr");

            entity.Property(e => e.CommentDate).HasColumnType("datetime");
            entity.Property(e => e.CommentText).IsUnicode(false);
            entity.Property(e => e.CommentType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VCommentSoln>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_comment_soln");

            entity.Property(e => e.CommentDate).HasColumnType("datetime");
            entity.Property(e => e.CommentText).IsUnicode(false);
            entity.Property(e => e.CommentType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VDepartment>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_department");

            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ShortName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VForecast>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_forecast");

            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ActualDay)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.ActualMonth)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.ActualYear)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.CalendarMonth)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.CalendarMonthName)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CalendarMonthShortname)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.CgiMonth)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CgiMonthLong)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CgiMonthName)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CgiMonthShortname)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.CgiWeek)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CgiWeekFriendly)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CgiYear)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.CityMonth)
                .HasMaxLength(8)
                .IsUnicode(false);
            entity.Property(e => e.CityMonthLong)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CityWeekFriendly)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CityYear)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.DayOfWeekName)
                .HasMaxLength(9)
                .IsUnicode(false);
            entity.Property(e => e.DayOfWeekShortname)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.HolidayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ProjectName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ProjectStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VInquiry>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_inquiry");

            entity.Property(e => e.PsaDescription)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaProjectCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.BillingAction)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerApplicationNum)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerTicket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ShortDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TaskDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TaskType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TimeType)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.TsComment)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TsDate).HasColumnType("datetime");
            entity.Property(e => e.TsHours).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<VMemberCustomerXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_member_customer_xref");

            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VMemberDepartmentXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_member_department_xref");

            entity.Property(e => e.Department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Member)
                .HasMaxLength(60)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VPoolApplicationXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_pool_application_xref");

            entity.Property(e => e.Application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Pool)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VPoolMemberXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_pool_member_xref");

            entity.Property(e => e.Member)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Pool)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VPoolTicket>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_pool_tickets");

            entity.Property(e => e.Application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustomerApplicationNum)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Pool)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ShortDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketType)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VSecurity>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_security");

            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Permission)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.SecurityRole)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VTask>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_task");

            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CustomerApplicationNum)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.TaskDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TaskStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TaskType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VTicket>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ticket");

            entity.Property(e => e.PsaCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.SrcaTicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CarbDueDate).HasColumnType("datetime");
            entity.Property(e => e.ClosedByName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ClosedDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerApplicationNum)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerTicket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.HoldReason)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ImplementationDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedByName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.Priority)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectEndDate).HasColumnType("datetime");
            entity.Property(e => e.ProjectNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectStartDate).HasColumnType("datetime");
            entity.Property(e => e.ProposalDeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.Requestor)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.RequiredDate).HasColumnType("datetime");
            entity.Property(e => e.ResolutionContactDate).HasColumnType("datetime");
            entity.Property(e => e.ResolutionContactMethod)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ResolutionContactPerson)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.ResolvedDate).HasColumnType("datetime");
            entity.Property(e => e.ScheduledUatStartDate).HasColumnType("datetime");
            entity.Property(e => e.ScheduledDeploymentDate).HasColumnType("datetime");
            entity.Property(e => e.ShortDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketType)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VTicketDept>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ticket_dept");

            entity.Property(e => e.Application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.CustomerApplicationNum)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ShortDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketType)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VTime>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_time");

            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaProjectCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.BillingAction)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerApplicationNum)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerTicket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ShortDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TaskDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TaskType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TsComment)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TsDate).HasColumnType("datetime");
            entity.Property(e => e.TsUpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<VTimeAll>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_time_all");

            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaProjectCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.BillingAction)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerApplicationNum)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerTicket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ShortDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TaskDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TaskType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TimeType)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.TsComment)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TsDate).HasColumnType("datetime");
            entity.Property(e => e.TsEnteredDate).HasColumnType("datetime");
            entity.Property(e => e.TsUpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<VWeek>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_week");

            entity.Property(e => e.CgiMonth)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CgiWeek)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaCaut>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_CAUT");

            entity.Property(e => e.CautAuthBy)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CautComment)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.CautDate).HasColumnType("datetime");
            entity.Property(e => e.CautReason)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Ticket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaLmtProject>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_LMT_project");

            entity.Property(e => e.LmtProjectName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.LmtStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.ProjectType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<VaActivity>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_activity");

            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaBillingAction)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaAmProject>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_am_project");

            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectManager)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ProjectName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ProjectStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectType)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaApplication>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_application");

            entity.Property(e => e.Application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ApplicationNum)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ApplicationType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaAssignee>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_assignees");

            entity.Property(e => e.Assignees)
                .HasMaxLength(8000)
                .IsUnicode(false);
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaAssignment>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_assignment");

            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ProjectName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ProjectStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaCustomer>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_customer");

            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaDepartment>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_department");

            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ShortName)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaMember>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_member");

            entity.Property(e => e.EnterpriseId)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberPsaNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.MemberEmail)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.MemberFirstName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberLastName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberShortName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberTaxLocation)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaMemberCustomerXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_member_customer_xref");

            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaMemberDepartmentXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_member_department_xref");

            entity.Property(e => e.Department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Member)
                .HasMaxLength(60)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaPoolApplicationXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_pool_application_xref");

            entity.Property(e => e.Application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Pool)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaPoolMemberXref>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_pool_member_xref");

            entity.Property(e => e.Member)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Pool)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaTask>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_task");

            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CustomerApplicationNum)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.TaskDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TaskStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TaskType)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaTicket>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_ticket");

            entity.Property(e => e.PsaCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.SrcaTicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Application)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CarbDueDate).HasColumnType("datetime");
            entity.Property(e => e.ClosedByName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ClosedDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerApplicationNum)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CustomerTicket)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Department)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.DisplayName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.HoldReason)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ImplementationDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedByName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.Priority)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectEndDate).HasColumnType("datetime");
            entity.Property(e => e.ProjectNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ProjectStartDate).HasColumnType("datetime");
            entity.Property(e => e.ProposalDeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.Requestor)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.RequiredDate).HasColumnType("datetime");
            entity.Property(e => e.ResolutionContactDate).HasColumnType("datetime");
            entity.Property(e => e.ResolutionContactPerson)
                .HasMaxLength(75)
                .IsUnicode(false);
            entity.Property(e => e.ResolvedDate).HasColumnType("datetime");
            entity.Property(e => e.ScheduledUatStartDate).HasColumnType("datetime");
            entity.Property(e => e.ScheduledDeploymentDate).HasColumnType("datetime");
            entity.Property(e => e.ShortDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketType)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VaTicketTask>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("va_ticket_task");

            entity.Property(e => e.PsaActivityCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PsaProjectCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.BillingAction)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Customer)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.MemberDisplayName)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.ShortDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TaskDescription)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TicketNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.TicketStatus)
                .HasMaxLength(30)
                .IsUnicode(false);
        });
        modelBuilder.HasSequence("week_seq");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
